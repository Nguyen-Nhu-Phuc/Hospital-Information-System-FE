using System;
using System.Threading.Tasks;
using MediCoreHIS.Web.Helpers;
using MediCoreHIS.Web.Services.Api;
using MediCoreHIS.Web.Services.Authorization;

namespace MediCoreHIS.Web.Pages.Inventory
{
    public partial class InventoryPage : BasePage
    {
        protected override string RequiredPermission => "pharmacy.read";
        protected override string ActiveNavKey => "inventory";

        protected async void Page_Load(object sender, EventArgs e)
        {
            pnlStockActions.Visible = PermissionService.HasPermission("pharmacy.stock.write");
            if (!IsPostBack) await LoadInventoryAsync();
        }

        protected async void btnCreateBatch_Click(object sender, EventArgs e)
        {
            Guid medId;
            if (!Guid.TryParse(txtBatchMedId.Text.Trim(), out medId) || string.IsNullOrWhiteSpace(txtBatchNum.Text) || string.IsNullOrWhiteSpace(txtBatchExp.Text))
            {
                alertBanner.ShowError("Vui lòng nhập đầy đủ GUID thuốc, số lô và hạn sử dụng.");
                return;
            }
            var res = await new PharmacyApiService().CreateBatchAsync(medId, txtBatchNum.Text.Trim(), txtBatchExp.Text.Trim());
            if (!HandleApiFailure(res, alertBanner))
            {
                txtStockBatchId.Text = res.Data.Id.ToString();
                alertBanner.ShowSuccess($"Đã tạo lô thuốc {res.Data.Id}.");
                await LoadInventoryAsync();
            }
        }

        protected async void btnChangeStock_Click(object sender, EventArgs e)
        {
            Guid batchId;
            int qty;
            if (!Guid.TryParse(txtStockBatchId.Text.Trim(), out batchId) || !int.TryParse(txtStockQty.Text, out qty) || qty == 0 || string.IsNullOrWhiteSpace(txtStockRef.Text))
            {
                alertBanner.ShowError("Vui lòng nhập GUID lô, số lượng khác 0 và mã chứng từ.");
                return;
            }
            var res = await new PharmacyApiService().ChangeBatchStockAsync(batchId, qty, txtStockRef.Text.Trim());
            if (!HandleApiFailure(res, alertBanner))
            {
                alertBanner.ShowSuccess($"Đã cập nhật tồn lô. Tồn hiện tại: {res.Data?.QuantityOnHand}.");
                await LoadInventoryAsync();
            }
        }

        private async Task LoadInventoryAsync()
        {
            var svc = new PharmacyApiService();
            var stock = await svc.GetInventoryStockAsync();
            if (!HandleApiFailure(stock, alertBanner))
            {
                rptStock.DataSource = stock.Data;
                rptStock.DataBind();
            }
            var mov = await svc.GetInventoryMovementsAsync();
            if (mov.IsSuccess)
            {
                rptMovements.DataSource = mov.Data;
                rptMovements.DataBind();
            }
        }
    }
}
