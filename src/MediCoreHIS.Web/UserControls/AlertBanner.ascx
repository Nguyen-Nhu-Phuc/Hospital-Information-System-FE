<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="AlertBanner.ascx.cs" Inherits="MediCoreHIS.Web.UserControls.AlertBanner" %>
<asp:Panel ID="pnlAlert" runat="server" Visible="false" role="alert" aria-live="assertive">
    <div class="mc-alert-content">
        <div class="mc-alert-title"><asp:Literal ID="litTitle" runat="server" /></div>
        <div><asp:Literal ID="litMessage" runat="server" /></div>
    </div>
</asp:Panel>
