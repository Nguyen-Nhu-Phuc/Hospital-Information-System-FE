<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="EmptyState.ascx.cs" Inherits="MediCoreHIS.Web.UserControls.EmptyState" %>
<asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="mc-empty-state">
    <div class="mc-body-emphasis mc-mb-xs"><asp:Literal ID="litTitle" runat="server" /></div>
    <div class="mc-caption"><asp:Literal ID="litDescription" runat="server" /></div>
</asp:Panel>
