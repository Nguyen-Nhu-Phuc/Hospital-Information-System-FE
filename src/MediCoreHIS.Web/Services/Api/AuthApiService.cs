using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MediCoreHIS.Web.Models;
using MediCoreHIS.Web.Services.Authentication;

namespace MediCoreHIS.Web.Services.Api
{
    public sealed class AuthApiService
    {
        private readonly ApiClient _client = new ApiClient();

        public async Task<ApiResult<UserProfileDto>> LoginAsync(string email, string password)
        {
            var login = await _client.PostAsync<AuthResponse>("auth/login", new LoginRequest
            {
                Email = email?.Trim(),
                Password = password
            }, requireAuth: false).ConfigureAwait(false);

            if (!login.IsSuccess || login.Data == null)
            {
                return ApiResult<UserProfileDto>.Fail(login.StatusCode, login.ErrorMessage, login.Problem);
            }

            SessionAuthStore.SetTokens(login.Data);
            var me = await _client.GetAsync<UserProfileDto>("auth/me").ConfigureAwait(false);
            if (!me.IsSuccess || me.Data == null)
            {
                SessionAuthStore.Clear();
                return ApiResult<UserProfileDto>.Fail(me.StatusCode, me.ErrorMessage, me.Problem);
            }

            SessionAuthStore.SetProfile(me.Data);
            return me;
        }

        public async Task LogoutAsync()
        {
            var refresh = SessionAuthStore.RefreshToken;
            if (!string.IsNullOrWhiteSpace(refresh))
            {
                await _client.PostAsync<object>("auth/logout", new RefreshRequest { RefreshToken = refresh }).ConfigureAwait(false);
            }
            SessionAuthStore.Clear();
        }

        public Task<ApiResult<object>> ChangePasswordAsync(string currentPassword, string newPassword) =>
            _client.PostAsync<object>("auth/change-password", new ChangePasswordRequest
            {
                CurrentPassword = currentPassword,
                NewPassword = newPassword
            });

        public Task<ApiResult<PagedResult<UserSummaryDto>>> GetUsersAsync(int page = 1, int size = 20) =>
            _client.GetAsync<PagedResult<UserSummaryDto>>($"users?page={page}&size={size}");

        public Task<ApiResult<UserSummaryDto>> CreateUserAsync(CreateUserRequest request) =>
            _client.PostAsync<UserSummaryDto>("users", request);

        public Task<ApiResult<UserSummaryDto>> SetUserStateAsync(Guid userId, bool isActive) =>
            _client.PutAsync<UserSummaryDto>($"users/{userId}/state", new { isActive });

        public Task<ApiResult<object>> ResetPasswordAsync(Guid userId, string newPassword) =>
            _client.PostAsync<object>($"users/{userId}/reset-password", new { newPassword });

        public Task<ApiResult<object>> SetUserRolesAsync(Guid userId, IReadOnlyList<string> roles) =>
            _client.PutAsync<object>($"users/{userId}/roles", new { roles });

        public Task<ApiResult<List<RoleDto>>> GetRolesAsync() =>
            _client.GetAsync<List<RoleDto>>("roles");

        public Task<ApiResult<List<PermissionDto>>> GetPermissionsAsync() =>
            _client.GetAsync<List<PermissionDto>>("permissions");

        public Task<ApiResult<object>> SetRolePermissionsAsync(Guid roleId, IReadOnlyList<string> permissions) =>
            _client.PutAsync<object>($"roles/{roleId}/permissions", new { permissions });
    }
}
