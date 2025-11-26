
Imports System.Web.ModelBinding
Imports WingTipToys.Models

Public Class ProdutoDetalhes
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Public Function GetProduto(<QueryString("produtoID")> produtoId As System.Nullable(Of Integer),
                               <RouteData> produtoNome As String) As IQueryable(Of Produto)

        Dim _db = New ProdutoContexto()
        Dim query As IQueryable(Of Produto) = _db.Produtos

        If produtoId.HasValue AndAlso produtoId > 0 Then
            query = query.Where(Function(p) p.ProdutoID = produtoId)


        ElseIf Not String.IsNullOrEmpty(produtoNome) Then
            query = query.Where(Function(p) String.Compare(p.ProdutoNome, produtoNome) = 0)

        Else
            query = Nothing
        End If

        Return query
    End Function

End Class