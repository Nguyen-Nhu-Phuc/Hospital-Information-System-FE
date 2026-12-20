using System;
using System.Configuration;

namespace MediCoreHIS.Web.Configuration
{
    public static class AppSettings
    {
        public static string ApiBaseUrl
        {
            get
            {
                var url = ConfigurationManager.AppSettings["ApiBaseUrl"];
                if (string.IsNullOrWhiteSpace(url))
                {
                    throw new InvalidOperationException("AppSetting 'ApiBaseUrl' is required.");
                }
                return url.EndsWith("/", StringComparison.Ordinal) ? url : url + "/";
            }
        }

        public static string SignalRHubUrl =>
            ConfigurationManager.AppSettings["SignalRHubUrl"] ?? string.Empty;

        public static int ApiTimeoutSeconds
        {
            get
            {
                int seconds;
                return int.TryParse(ConfigurationManager.AppSettings["ApiTimeoutSeconds"], out seconds) && seconds > 0
                    ? seconds
                    : 30;
            }
        }

        public static string HospitalName =>
            ConfigurationManager.AppSettings["HospitalName"] ?? "MediCore HIS";

        public static string TimeZoneId =>
            ConfigurationManager.AppSettings["TimeZoneId"] ?? "SE Asia Standard Time";
    }
}
