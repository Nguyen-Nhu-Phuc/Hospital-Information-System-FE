using System;
using System.Web;
using System.Web.UI;
using MediCoreHIS.Web.Models;
using MediCoreHIS.Web.Services.Authentication;
using MediCoreHIS.Web.Services.Authorization;

namespace MediCoreHIS.Web.Helpers
{
    /// <summary>
    /// Base class for authenticated MediCore HIS Web Forms pages.
    /// Enforces CSRF ViewStateUserKey, server-side session authentication, and optional permission gating.
    /// </summary>
    public abstract class BasePage : Page
    {
        protected virtual string RequiredPermission => null;
        protected virtual string ActiveNavKey => string.Empty;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            if (Session != null && !string.IsNullOrEmpty(Session.SessionID))
            {
                ViewStateUserKey = Session.SessionID;
            }
        }

        protected override void OnPreLoad(EventArgs e)
        {
            base.OnPreLoad(e);
            if (!SessionAuthStore.IsAuthenticated)
            {
                var returnUrl = HttpUtility.UrlEncode(Request.RawUrl);
                Response.Redirect($"~/Pages/Authentication/Login.aspx?returnUrl={returnUrl}", true);
                return;
            }

            if (!string.IsNullOrWhiteSpace(RequiredPermission) && !PermissionService.HasPermission(RequiredPermission))
            {
                Response.Redirect("~/Pages/Errors/Forbidden.aspx", true);
                return;
            }
        }

        protected bool HandleApiFailure<T>(ApiResult<T> result, UserControls.AlertBanner banner)
        {
            if (result == null)
            {
                banner?.ShowError("Không nhận được phản hồi từ máy chủ API.");
                return true;
            }
            if (result.IsSuccess) return false;

            if (result.IsUnauthorized)
            {
                SessionAuthStore.Clear();
                var returnUrl = HttpUtility.UrlEncode(Request.RawUrl);
                Response.Redirect($"~/Pages/Authentication/Login.aspx?returnUrl={returnUrl}", true);
                return true;
            }

            if (result.IsForbidden)
            {
                banner?.ShowError("Bạn không có quyền thực hiện thao tác này (HTTP 403).");
                return true;
            }

            banner?.ShowError(result.ErrorMessage);
            return true;
        }

        protected Guid ParseQueryGuid(string key)
        {
            Guid value;
            return Guid.TryParse(Request.QueryString[key], out value) ? value : Guid.Empty;
        }

        protected int ParseQueryPage()
        {
            int page;
            return int.TryParse(Request.QueryString["page"], out page) && page > 0 ? page : 1;
        }

        public string GetActiveNavKey() => ActiveNavKey;
    }
}
