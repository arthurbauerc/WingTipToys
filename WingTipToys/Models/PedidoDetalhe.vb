
Imports System.ComponentModel.DataAnnotations

Public Class PedidoDetalhe

    Public Property PedidoDetalheId As Integer
    Public Property PedidoId As Integer
    Public Property NomeUsuario As String
    Public Property ProdutoId As Integer
    Public Property Quantidade As Integer

    Public Property PrecoUnitario() As System.Nullable(Of Double)
        Get
            Return m_PrecoUnitario
        End Get
        Set(value As System.Nullable(Of Double))
            m_PrecoUnitario = value
        End Set
    End Property
    Private m_PrecoUnitario As System.Nullable(Of Double)

End Class