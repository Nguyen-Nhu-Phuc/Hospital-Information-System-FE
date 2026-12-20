<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Pagination.ascx.cs" Inherits="MediCoreHIS.Web.UserControls.Pagination" %>
<asp:Panel ID="pnlPager" runat="server" Visible="false" CssClass="mc-pagination" role="navigation" aria-label="Phân trang">
    <div><asp:Literal ID="litSummary" runat="server" /></div>
    <div class="mc-pagination-controls">
        <asp:HyperLink ID="lnkPrev" runat="server" CssClass="mc-btn mc-btn-tertiary mc-btn-sm" Text="Trang trước" />
        <span class="mc-caption" style="padding:0 8px;"><asp:Literal ID="litPageInfo" runat="server" /></span>
        <asp:HyperLink ID="lnkNext" runat="server" CssClass="mc-btn mc-btn-tertiary mc-btn-sm" Text="Trang sau" />
    </div>
</asp:Panel>
