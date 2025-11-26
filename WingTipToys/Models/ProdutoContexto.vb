Imports System.Data.Entity

Namespace Models

    Public Class ProdutoContexto
        Inherits DbContext

        Public Sub New()
            MyBase.New("WingtipToys")
        End Sub

        Public Property Categorias() As DbSet(Of Categoria)
        Public Property Produtos() As DbSet(Of Produto)
        Public Property CarrinhoItens() As DbSet(Of CarrinhoItem)
        Public Property Pedido As DbSet(Of Pedido)
        Public Property PedidoDetalhe As DbSet(Of PedidoDetalhe)

    End Class
End Namespace