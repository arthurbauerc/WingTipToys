<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="AdminPage.aspx.vb" Inherits="WingTipToys.AdminPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Administração</h1>
    <hr />
    <h3>Incluir Produto:</h3>
    <table>
        <tr>
            <td><asp:Label ID="LabelAddCategoria" runat="server">Categoria:</asp:Label></td>
            <td>
                <asp:DropDownList ID="DropDownAddCategory" runat="server" 
                    ItemType="WingTipToys.Models.Categoria" 
                    SelectMethod="GetCategorias" DataTextField="CategoriaNome" 
                    DataValueField="CategoriaID" >
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td><asp:Label ID="LabelAddNome" runat="server">Nome:</asp:Label></td>
            <td>
                <asp:TextBox ID="AddProdutoNome" runat="server" Width="217px"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Text="* Nome obrigatório." ControlToValidate="AddProdutoNome" SetFocusOnError="true" Display="Dynamic"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td><asp:Label ID="LabelAddDescricao" runat="server">Descrição:</asp:Label></td>
            <td>
                <asp:TextBox ID="AddProdutoDescricao" runat="server" Width="213px"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Text="* Descrição obrigatória." ControlToValidate="AddProdutoDescricao" SetFocusOnError="true" Display="Dynamic"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td><asp:Label ID="LabelAddPreco" runat="server">Preço:</asp:Label></td>
            <td>
                <asp:TextBox ID="AddProdutoPreco" runat="server" Width="213px"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Text="* Preço obrigatório." ControlToValidate="AddProdutoPreco" SetFocusOnError="true" Display="Dynamic"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" Text="* Preço inválido." ControlToValidate="AddProdutoPreco" SetFocusOnError="True" Display="Dynamic" ValidationExpression="^[0-9]*(\.)?[0-9]?[0-9]?$"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td><asp:Label ID="LabelAddImagemArquivo" runat="server">Arq. Imagem:</asp:Label></td>
            <td>
                <asp:FileUpload ID="ProdutoImagem" runat="server" Width="359px" />
                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Text="* Imagem obrigatória." ControlToValidate="ProdutoImagem" SetFocusOnError="true" Display="Dynamic"></asp:RequiredFieldValidator>
            </td>
        </tr>
    </table>
    <br />
    <asp:Button ID="AddProdutoButton" runat="server" Text="Adicionar Produto"  CausesValidation="true"/>
    <asp:Label ID="LabelAddStatus" runat="server" Text=""></asp:Label>
    <br />
    <h3>Remover Produto:</h3>
    <table>
        <tr>
            <td><asp:Label ID="LabelRemoveProduct" runat="server">Produto:</asp:Label></td>
            <td>
                <asp:DropDownList ID="DropDownRemoveProduto" runat="server" ItemType="WingTipToys.Models.Produto" 
                    SelectMethod="GetProdutos" AppendDataBoundItems="true" 
                    DataTextField="ProdutoNome" DataValueField="ProdutoID" >
                </asp:DropDownList>
            </td>
        </tr>
    </table>
    <asp:Button ID="RemoveProdutoButton" runat="server" Text="Remover Produto" CausesValidation="false"/>
    <asp:Label ID="LabelRemoveStatus" runat="server" Text=""></asp:Label>
</asp:Content>