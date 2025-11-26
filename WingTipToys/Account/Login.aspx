<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Login.aspx.vb" Inherits="WingTipToys.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Login</h2>
    <asp:Login ID="LoginCtrl" runat="server" OnLoggedIn="LoginCtrl_LoggedIn" 
        CreateUserText="Registrar-se" CreateUserUrl="Register.aspx">
    </asp:Login>
</asp:Content>
