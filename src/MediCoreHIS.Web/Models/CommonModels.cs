using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace MediCoreHIS.Web.Models
{
    public sealed class PagedResult<T>
    {
        [JsonProperty("items")]
        public List<T> Items { get; set; } = new List<T>();

        [JsonProperty("pageNumber")]
        public int PageNumber { get; set; } = 1;

        [JsonProperty("pageSize")]
        public int PageSize { get; set; } = 20;

        [JsonProperty("total")]
        public int Total { get; set; }

        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)Total / PageSize) : 1;
    }

    public sealed class IdResponse
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }
    }

    public sealed class VersionResponse
    {
        [JsonProperty("versionNumber")]
        public int VersionNumber { get; set; }
    }

    public sealed class CountResponse
    {
        [JsonProperty("count")]
        public int Count { get; set; }
    }

    public sealed class QuantityResponse
    {
        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        [JsonProperty("quantityOnHand")]
        public int QuantityOnHand { get; set; }
    }

    public sealed class ProblemDetailsDto
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("detail")]
        public string Detail { get; set; }

        [JsonProperty("instance")]
        public string Instance { get; set; }

        [JsonProperty("traceId")]
        public string TraceId { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("errors")]
        public Dictionary<string, string[]> Errors { get; set; }
    }

    public sealed class ApiResult<T>
    {
        public bool IsSuccess { get; private set; }
        public int StatusCode { get; private set; }
        public T Data { get; private set; }
        public string ErrorMessage { get; private set; }
        public ProblemDetailsDto Problem { get; private set; }
        public bool IsUnauthorized => StatusCode == 401;
        public bool IsForbidden => StatusCode == 403;
        public bool IsNotFound => StatusCode == 404;
        public bool IsConflict => StatusCode == 409;

        public static ApiResult<T> Ok(T data, int statusCode = 200) =>
            new ApiResult<T> { IsSuccess = true, StatusCode = statusCode, Data = data };

        public static ApiResult<T> Fail(int statusCode, string message, ProblemDetailsDto problem = null) =>
            new ApiResult<T> { IsSuccess = false, StatusCode = statusCode, ErrorMessage = message, Problem = problem };
    }

    public sealed class FileDownloadResult
    {
        public byte[] Content { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
    }
}
