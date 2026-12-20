using System.Web.UI;
using MediCoreHIS.Web.Helpers;

namespace MediCoreHIS.Web.UserControls
{
    public partial class EmptyState : UserControl
    {
        public void Show(string title, string description)
        {
            pnlEmpty.Visible = true;
            litTitle.Text = FormatHelper.Encode(title);
            litDescription.Text = FormatHelper.Encode(description);
        }

        public void Hide()
        {
            pnlEmpty.Visible = false;
        }
    }
}
