<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ErrorPage.aspx.vb" Inherits="WingTipToys.ErrorPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Erro:</h2>
    <p></p>
    <asp:Label ID="FriendlyErrorMsg" runat="server" Text="Label" Font-Size="Large" style="color: red"></asp:Label>

    <asp:Panel ID="DetailedErrorPanel" runat="server" Visible="false">
        <p>
            <b>Erro Detalhado:</b><br />
            <asp:Label ID="ErrorDetailedMsg" runat="server" Font-Size="Small" /><br />
        </p>
        <p>
            <b>Onde foi tratado:</b><br />
            <asp:Label ID="ErrorHandler" runat="server" Font-Size="Small" /><br />
        </p>
        <p>
            <b>Mensagem Interna:</b><br />
            <asp:Label ID="InnerMessage" runat="server" Font-Size="Small" /><br />
        </p>
        <pre style="font-size: 10px;">
            <asp:Label ID="InnerTrace" runat="server"  />
        </pre>
    </asp:Panel>
</asp:Content>