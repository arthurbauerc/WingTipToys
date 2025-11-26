<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ProdutoLista.aspx.vb" Inherits="WingTipToys.ProdutoLista" %>

<%@ Import Namespace="WingTipToys.Models" %>

<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
    <section class="featured">
        <div class="content-wrapper">
            <hgroup class="title">
                <h1><%: Page.Title %></h1>
            </hgroup>
            <section class="featured">
                <ul>
                    <asp:ListView ID="produtoLista" runat="server" DataKeyNames="ProdutoID"
                        GroupItemCount="3" SelectMethod="GetProdutos">
                        <EmptyDataTemplate>
                            <table id="Table1" runat="server">
                                <tr>
                                    <td>Nenhum dado foi retornado.</td>
                                </tr>
                            </table>
                        </EmptyDataTemplate>
                        <EmptyItemTemplate>
                            <td id="Td1" runat="server" />
                        </EmptyItemTemplate>
                        <GroupTemplate>
                            <tr id="itemPlaceholderContainer" runat="server">
                                <td id="itemPlaceholder" runat="server"></td>
                            </tr>
                        </GroupTemplate>
                        <ItemTemplate>
                            <td id="Td2" runat="server">
                                <table>
                                    <tr>
                                        <td>&nbsp;</td>
                                        <td>
                                            <a href='<%# GetRouteUrl("ProdutoPorNomeRoute", New With {.produtoNome = Eval("ProdutoNome")}) %>'>
                                                <img src="/Catalog/Images/Thumbs/<%# Eval("CaminhoImagem")%>" width="100" height="75" border="1" />
                                            </a>

                                            <a href='<%# GetRouteUrl("ProdutoPorNomeRoute", New With {.produtoNome = Eval("ProdutoNome")}) %>'>
                                                <span class="ProdutoNome"><%# Eval("ProdutoNome")%></span>
                                            </a>
                                            <br />
                                            <span class="PrecoUnitario">
                                                <b>Preço : </b><%# String.Format("{0:c}", Eval("PrecoUnitario"))%>
                                            </span>
                                            <br />

                                            <a href="/IncluirNoCarrinho.aspx?produtoID=<%# Eval("ProdutoID") %>">
                                                <span class="ProdutoListaItem">
                                                    <b>Incluir no Carrinho<b>
                                                </span>
                                            </a>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </ItemTemplate>
                        <LayoutTemplate>
                            <table id="Table2" runat="server">
                                <tr id="Tr1" runat="server">
                                    <td id="Td3" runat="server">
                                        <table id="groupPlaceholderContainer" runat="server">
                                            <tr id="groupPlaceholder" runat="server"></tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr id="Tr2" runat="server">
                                    <td id="Td4" runat="server"></td>
                                </tr>
                            </table>
                        </LayoutTemplate>
                    </asp:ListView>
                </ul>
            </section>
        </div>
    </section>

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
</asp:Content>
