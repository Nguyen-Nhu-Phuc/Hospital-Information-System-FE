<%@ WebHandler Language="C#" Class="MediCoreHIS.Web.Handlers.NotificationProxyHandler" %>

using System;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using MediCoreHIS.Web.Services.Api;
using MediCoreHIS.Web.Services.Authentication;
using Newtonsoft.Json;

namespace MediCoreHIS.Web.Handlers
{
    public sealed class NotificationProxyHandler : HttpTaskAsyncHandler, IReadOnlySessionState
    {
        public override async Task ProcessRequestAsync(HttpContext context)
        {
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);

            if (!SessionAuthStore.IsAuthenticated)
            {
                context.Response.StatusCode = 401;
                context.Response.Write("{\"error\":\"Unauthorized\"}");
                return;
            }

            var action = (context.Request.QueryString["action"] ?? string.Empty).Trim().ToLowerInvariant();
            if (action == "unread")
            {
                var ops = new OperationsApiService();
                var res = await ops.GetUnreadNotificationCountAsync().ConfigureAwait(false);
                var count = res.IsSuccess && res.Data != null ? res.Data.Count : 0;
                context.Response.Write(JsonConvert.SerializeObject(new { count }));
                return;
            }

            if (action == "hub-token")
            {
                // Provides only the short-lived access token to SignalR JS client in memory; refresh token never leaves server session.
                context.Response.Write(JsonConvert.SerializeObject(new { token = SessionAuthStore.AccessToken ?? string.Empty }));
                return;
            }

            context.Response.StatusCode = 400;
            context.Response.Write("{\"error\":\"Unknown action\"}");
        }
    }
}
