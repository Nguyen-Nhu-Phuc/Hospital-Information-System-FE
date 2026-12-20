<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="PageHeader.ascx.cs" Inherits="MediCoreHIS.Web.UserControls.PageHeader" %>
<div class="mc-page-header">
    <div>
        <nav aria-label="Đường dẫn">
            <ol class="mc-breadcrumbs">
                <li><a href="<%= ResolveUrl("~/Pages/Dashboard/Default.aspx") %>">Tổng quan</a></li>
                <asp:PlaceHolder ID="phSection" runat="server" Visible="false">
                    <li><asp:Literal ID="litSection" runat="server" /></li>
                </asp:PlaceHolder>
                <li aria-current="page"><asp:Literal ID="litBreadcrumbTitle" runat="server" /></li>
            </ol>
        </nav>
        <h1 class="mc-page-title"><asp:Literal ID="litTitle" runat="server" /></h1>
        <asp:Panel ID="pnlSubtitle" runat="server" Visible="false" CssClass="mc-caption mc-mt-xs">
            <asp:Literal ID="litSubtitle" runat="server" />
        </asp:Panel>
    </div>
</div>
