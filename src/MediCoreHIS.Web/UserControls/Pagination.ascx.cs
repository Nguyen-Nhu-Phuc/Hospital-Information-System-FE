using System;
using System.Web.UI;

namespace MediCoreHIS.Web.UserControls
{
    public partial class Pagination : UserControl
    {
        public void Bind(string baseUrl, int pageNumber, int pageSize, int total)
        {
            if (total <= 0)
            {
                pnlPager.Visible = false;
                return;
            }
            pnlPager.Visible = true;
            var totalPages = Math.Max(1, (int)Math.Ceiling((double)total / Math.Max(1, pageSize)));
            var separator = baseUrl.Contains("?") ? "&" : "?";

            litSummary.Text = $"Hiển thị trang {pageNumber}/{totalPages} — Tổng {total:N0} bản ghi";
            litPageInfo.Text = $"{pageNumber} / {totalPages}";

            lnkPrev.Visible = pageNumber > 1;
            lnkPrev.NavigateUrl = $"{baseUrl}{separator}page={pageNumber - 1}";

            lnkNext.Visible = pageNumber < totalPages;
            lnkNext.NavigateUrl = $"{baseUrl}{separator}page={pageNumber + 1}";
        }
    }
}
