using System;
using System.Collections.Generic;
using System.Web;
using MediCoreHIS.Web.Models;

namespace MediCoreHIS.Web.Services.Authentication
{
    /// <summary>
    /// Stores JWT access token, refresh token, and user profile strictly in server-side ASP.NET Session.
    /// Refresh tokens are never emitted into browser markup, cookies, or localStorage.
    /// </summary>
    public static class SessionAuthStore
    {
        private const string AccessTokenKey = "MC_AccessToken";
        private const string RefreshTokenKey = "MC_RefreshToken";
        private const string ExpiresAtKey = "MC_ExpiresAt";
        private const string ProfileKey = "MC_UserProfile";

        private static HttpSessionStateBase Session
        {
            get
            {
                var ctx = HttpContext.Current;
                return ctx?.Session != null ? new HttpSessionStateWrapper(ctx.Session) : null;
            }
        }

        public static bool IsAuthenticated =>
            Session != null &&
            !string.IsNullOrWhiteSpace(AccessToken) &&
            CurrentUser != null;

        public static string AccessToken => Session?[AccessTokenKey] as string;

        public static string RefreshToken => Session?[RefreshTokenKey] as string;

        public static DateTimeOffset? ExpiresAt => Session?[ExpiresAtKey] as DateTimeOffset?;

        public static UserProfileDto CurrentUser => Session?[ProfileKey] as UserProfileDto;

        public static IReadOnlyList<string> Roles =>
            CurrentUser?.Roles ?? (IReadOnlyList<string>)Array.Empty<string>();

        public static void SetTokens(AuthResponse auth)
        {
            if (Session == null || auth == null) return;
            Session[AccessTokenKey] = auth.AccessToken;
            Session[RefreshTokenKey] = auth.RefreshToken;
            Session[ExpiresAtKey] = auth.ExpiresAt;
        }

        public static void SetProfile(UserProfileDto profile)
        {
            if (Session == null) return;
            Session[ProfileKey] = profile;
        }

        public static void Clear()
        {
            if (Session == null) return;
            Session.Remove(AccessTokenKey);
            Session.Remove(RefreshTokenKey);
            Session.Remove(ExpiresAtKey);
            Session.Remove(ProfileKey);
            Session.Abandon();
        }
    }
}
