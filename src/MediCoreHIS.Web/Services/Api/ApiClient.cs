using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MediCoreHIS.Web.Configuration;
using MediCoreHIS.Web.Models;
using MediCoreHIS.Web.Services.Authentication;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace MediCoreHIS.Web.Services.Api
{
    /// <summary>
    /// Shared HttpClient wrapper for MediCore REST API (/api/v1/).
    /// Handles Bearer auth, transparent single-use refresh token rotation on 401,
    /// Problem Details parsing, and binary file downloads.
    /// </summary>
    public sealed class ApiClient
    {
        private static readonly HttpClient SharedHttpClient = CreateHttpClient();

        private static readonly JsonSerializerSettings JsonSettings = new JsonSerializerSettings
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            NullValueHandling = NullValueHandling.Ignore
        };

        private static HttpClient CreateHttpClient()
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            var client = new HttpClient
            {
                BaseAddress = new Uri(AppSettings.ApiBaseUrl),
                Timeout = TimeSpan.FromSeconds(AppSettings.ApiTimeoutSeconds)
            };
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }

        public Task<ApiResult<T>> GetAsync<T>(string relativeUrl, CancellationToken ct = default(CancellationToken)) =>
            SendAsync<T>(HttpMethod.Get, relativeUrl, null, true, ct);

        public Task<ApiResult<T>> PostAsync<T>(string relativeUrl, object body = null, bool requireAuth = true, CancellationToken ct = default(CancellationToken)) =>
            SendAsync<T>(HttpMethod.Post, relativeUrl, body, requireAuth, ct);

        public Task<ApiResult<T>> PutAsync<T>(string relativeUrl, object body, CancellationToken ct = default(CancellationToken)) =>
            SendAsync<T>(HttpMethod.Put, relativeUrl, body, true, ct);

        public async Task<ApiResult<FileDownloadResult>> DownloadFileAsync(string relativeUrl, CancellationToken ct = default(CancellationToken))
        {
            try
            {
                using (var req = BuildRequest(HttpMethod.Get, relativeUrl, null, true))
                using (var res = await SharedHttpClient.SendAsync(req, ct).ConfigureAwait(false))
                {
                    if (res.StatusCode == HttpStatusCode.Unauthorized && await TryRefreshTokenAsync(ct).ConfigureAwait(false))
                    {
                        using (var retryReq = BuildRequest(HttpMethod.Get, relativeUrl, null, true))
                        using (var retryRes = await SharedHttpClient.SendAsync(retryReq, ct).ConfigureAwait(false))
                        {
                            return await ReadFileResultAsync(retryRes).ConfigureAwait(false);
                        }
                    }
                    return await ReadFileResultAsync(res).ConfigureAwait(false);
                }
            }
            catch (TaskCanceledException)
            {
                return ApiResult<FileDownloadResult>.Fail(408, "Yêu cầu tải tệp vượt quá thời gian chờ.");
            }
            catch (HttpRequestException)
            {
                return ApiResult<FileDownloadResult>.Fail(503, "Không thể kết nối tới máy chủ API MediCore.");
            }
        }

        private async Task<ApiResult<T>> SendAsync<T>(HttpMethod method, string relativeUrl, object body, bool requireAuth, CancellationToken ct)
        {
            try
            {
                using (var request = BuildRequest(method, relativeUrl, body, requireAuth))
                using (var response = await SharedHttpClient.SendAsync(request, ct).ConfigureAwait(false))
                {
                    // Transparent refresh rotation on 401 for GET requests only (never auto-retry non-idempotent POST/PUT)
                    if (requireAuth && response.StatusCode == HttpStatusCode.Unauthorized && method == HttpMethod.Get)
                    {
                        if (await TryRefreshTokenAsync(ct).ConfigureAwait(false))
                        {
                            using (var retryRequest = BuildRequest(method, relativeUrl, body, true))
                            using (var retryResponse = await SharedHttpClient.SendAsync(retryRequest, ct).ConfigureAwait(false))
                            {
                                return await ParseResponseAsync<T>(retryResponse).ConfigureAwait(false);
                            }
                        }
                    }
                    return await ParseResponseAsync<T>(response).ConfigureAwait(false);
                }
            }
            catch (TaskCanceledException)
            {
                return ApiResult<T>.Fail(408, "Yêu cầu đến máy chủ API vượt quá thời gian chờ.");
            }
            catch (HttpRequestException)
            {
                return ApiResult<T>.Fail(503, "Không thể kết nối tới máy chủ API MediCore. Vui lòng kiểm tra cấu hình ApiBaseUrl.");
            }
        }

        private static HttpRequestMessage BuildRequest(HttpMethod method, string relativeUrl, object body, bool requireAuth)
        {
            var req = new HttpRequestMessage(method, relativeUrl.TrimStart('/'));
            if (requireAuth)
            {
                var token = SessionAuthStore.AccessToken;
                if (!string.IsNullOrWhiteSpace(token))
                {
                    req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }
            }
            if (body != null)
            {
                var json = JsonConvert.SerializeObject(body, JsonSettings);
                req.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }
            return req;
        }

        private async Task<bool> TryRefreshTokenAsync(CancellationToken ct)
        {
            var refresh = SessionAuthStore.RefreshToken;
            if (string.IsNullOrWhiteSpace(refresh)) return false;

            using (var req = BuildRequest(HttpMethod.Post, "auth/refresh", new RefreshRequest { RefreshToken = refresh }, false))
            using (var res = await SharedHttpClient.SendAsync(req, ct).ConfigureAwait(false))
            {
                if (!res.IsSuccessStatusCode)
                {
                    SessionAuthStore.Clear();
                    return false;
                }
                var payload = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
                var auth = JsonConvert.DeserializeObject<AuthResponse>(payload);
                if (auth == null || string.IsNullOrWhiteSpace(auth.AccessToken))
                {
                    SessionAuthStore.Clear();
                    return false;
                }
                SessionAuthStore.SetTokens(auth);
                return true;
            }
        }

        private static async Task<ApiResult<T>> ParseResponseAsync<T>(HttpResponseMessage response)
        {
            var status = (int)response.StatusCode;
            var raw = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                if (status == 204 || string.IsNullOrWhiteSpace(raw) || typeof(T) == typeof(object))
                {
                    return ApiResult<T>.Ok(default(T), status);
                }
                var data = JsonConvert.DeserializeObject<T>(raw);
                return ApiResult<T>.Ok(data, status);
            }

            ProblemDetailsDto problem = null;
            try
            {
                if (!string.IsNullOrWhiteSpace(raw))
                {
                    problem = JsonConvert.DeserializeObject<ProblemDetailsDto>(raw);
                }
            }
            catch
            {
                // Ignore non-JSON error payloads
            }

            var message = BuildUserErrorMessage(status, problem);
            return ApiResult<T>.Fail(status, message, problem);
        }

        private static async Task<ApiResult<FileDownloadResult>> ReadFileResultAsync(HttpResponseMessage response)
        {
            var status = (int)response.StatusCode;
            if (!response.IsSuccessStatusCode)
            {
                return ApiResult<FileDownloadResult>.Fail(status, BuildUserErrorMessage(status, null));
            }
            var bytes = await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
            var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";
            var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
                           ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
                           ?? "download.bin";
            return ApiResult<FileDownloadResult>.Ok(new FileDownloadResult
            {
                Content = bytes,
                ContentType = contentType,
                FileName = fileName
            }, status);
        }

        private static string BuildUserErrorMessage(int status, ProblemDetailsDto problem)
        {
            if (status == 401) return "Phiên đăng nhập đã hết hạn hoặc không hợp lệ. Vui lòng đăng nhập lại.";
            if (status == 403) return "Bạn không có quyền thực hiện thao tác này.";
            if (status == 404) return "Không tìm thấy dữ liệu hoặc bạn không có phạm vi truy cập.";
            if (status == 429) return "Quá nhiều yêu cầu trong thời gian ngắn. Vui lòng thử lại sau.";

            if (problem != null)
            {
                if (problem.Errors != null && problem.Errors.Count > 0)
                {
                    var flattened = problem.Errors.SelectMany(kv => kv.Value ?? Array.Empty<string>());
                    var joined = string.Join(" ", flattened);
                    if (!string.IsNullOrWhiteSpace(joined)) return joined;
                }
                if (!string.IsNullOrWhiteSpace(problem.Title)) return problem.Title;
                if (!string.IsNullOrWhiteSpace(problem.Error)) return problem.Error;
            }

            return status == 409
                ? "Xung đột dữ liệu hoặc trạng thái nghiệp vụ không hợp lệ."
                : "Yêu cầu không thành công (mã HTTP " + status + ").";
        }
    }
}
