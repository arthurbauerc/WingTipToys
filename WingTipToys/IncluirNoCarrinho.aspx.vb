Imports System.Diagnostics
Imports WingTipToys.Logic

Partial Public Class IncluirNoCarrinho
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim rawId As String = Request.QueryString("ProdutoID")
        Dim produtoId As Integer

        If Not String.IsNullOrEmpty(rawId) AndAlso Integer.TryParse(rawId, produtoId) Then

            Dim usuariosCarrinhoCompras As New CarrinhoActions()
            usuariosCarrinhoCompras.IncluirNoCarrinho(produtoId)

        Else
            Debug.Fail("ERRO : Falta o produtoId")
            Throw New Exception("ERRO : Não se pode carregar sem ID.")
        End If

        ' Redireciona para ver o carrinho
        Response.Redirect("Carrinho.aspx")
    End Sub

End Class