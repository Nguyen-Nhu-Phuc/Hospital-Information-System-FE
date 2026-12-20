using System;
using System.Web.UI;
using MediCoreHIS.Web.Helpers;

namespace MediCoreHIS.Web.UserControls
{
    public partial class PageHeader : UserControl
    {
        public string Section { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            litTitle.Text = FormatHelper.Encode(Title);
            litBreadcrumbTitle.Text = FormatHelper.Encode(Title);
            if (!string.IsNullOrWhiteSpace(Section))
            {
                phSection.Visible = true;
                litSection.Text = FormatHelper.Encode(Section);
            }
            if (!string.IsNullOrWhiteSpace(Subtitle))
            {
                pnlSubtitle.Visible = true;
                litSubtitle.Text = FormatHelper.Encode(Subtitle);
            }
        }
    }
}
