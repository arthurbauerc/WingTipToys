Imports System.ComponentModel.DataAnnotations
Imports WingTipToys.Models

Namespace Models
    Public Class CarrinhoItem
        <Key>
        Public Property ItemId() As String
            Get
                Return m_ItemId
            End Get
            Set(value As String)
                m_ItemId = value
            End Set
        End Property
        Private m_ItemId As String

        Public Property CarrinhoId() As String
            Get
                Return m_CarrinhoId
            End Get
            Set(value As String)
                m_CarrinhoId = value
            End Set
        End Property
        Private m_CarrinhoId As String

        Public Property Quantidade() As Integer
            Get
                Return m_Quantidade
            End Get
            Set(value As Integer)
                m_Quantidade = value
            End Set
        End Property
        Private m_Quantidade As Integer

        Public Property DataCriacao() As System.DateTime
            Get
                Return m_DataCriacao
            End Get
            Set(value As System.DateTime)
                m_DataCriacao = value
            End Set
        End Property
        Private m_DataCriacao As System.DateTime

        Public Property ProdutoId() As Integer
            Get
                Return m_ProdutoId
            End Get
            Set(value As Integer)
                m_ProdutoId = value
            End Set
        End Property
        Private m_ProdutoId As Integer

        Public Overridable Property Produto() As Produto
            Get
                Return m_Produto
            End Get
            Set(value As Produto)
                m_Produto = value
            End Set
        End Property
        Private m_Produto As Produto
    End Class
End Namespace