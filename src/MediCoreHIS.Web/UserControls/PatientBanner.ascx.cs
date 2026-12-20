using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Models;

namespace MediCoreHIS.Web.UserControls
{
    public partial class PatientBanner : UserControl
    {
        public void Bind(PatientDto patient, IEnumerable<AllergyDto> allergies = null)
        {
            if (patient == null)
            {
                pnlBanner.Visible = false;
                return;
            }
            pnlBanner.Visible = true;
            litCode.Text = FormatHelper.Encode(patient.Code);
            litFullName.Text = FormatHelper.Encode(patient.FullName);
            litDob.Text = FormatHelper.FormatDateString(patient.DateOfBirth);
            litSex.Text = FormatHelper.Encode(patient.Sex);
            litPhone.Text = FormatHelper.Encode(string.IsNullOrWhiteSpace(patient.Phone) ? "—" : patient.Phone);
            litStatusBadge.Text = FormatHelper.StatusBadgeHtml(patient.IsArchived ? "Inactive" : "Active");

            var list = allergies?.ToList();
            if (list != null && list.Count > 0)
            {
                pnlAllergies.Visible = true;
                litAllergies.Text = FormatHelper.Encode(string.Join(" | ", list.Select(a => $"{a.Substance} ({a.Severity}): {a.Reaction}")));
            }
            else
            {
                pnlAllergies.Visible = false;
            }
        }
    }
}
