Imports System.Web.ModelBinding
Imports WingTipToys.Models

Public Class ProdutoLista
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Public Function GetProdutos(<QueryString("id")> categoriaId As System.Nullable(Of Integer),
                                <RouteData> categoriaNome As String) As IQueryable(Of Produto)

        Dim _db = New ProdutoContexto()
        Dim query As IQueryable(Of Produto) = _db.Produtos

        If categoriaId.HasValue AndAlso categoriaId > 0 Then
            query = query.Where(Function(p) p.CategoriaID = categoriaId)
        End If


        If Not String.IsNullOrEmpty(categoriaNome) Then
            query = query.Where(Function(p) String.Compare(p.Categoria.CategoriaNome, categoriaNome) = 0)
        End If

        Return query
    End Function
End Class