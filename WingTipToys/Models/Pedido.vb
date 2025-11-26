Imports System.ComponentModel.DataAnnotations
Imports System.Collections.Generic
Imports System.ComponentModel

Public Class Pedido
    Public Property PedidoId() As Integer
        Get
            Return m_PedidoId
        End Get
        Set(value As Integer)
            m_PedidoId = value
        End Set
    End Property
    Private m_PedidoId As Integer

    Public Property PedidoData() As System.DateTime
        Get
            Return m_PedidoData
        End Get
        Set(value As System.DateTime)
            m_PedidoData = value
        End Set
    End Property
    Private m_PedidoData As System.DateTime

    Public Property NomeUsuario() As String
        Get
            Return m_NomeUsuario
        End Get
        Set(value As String)
            m_NomeUsuario = value
        End Set
    End Property
    Private m_NomeUsuario As String

    <Required(ErrorMessage:="O nome é obrigatório")>
    <DisplayName("Nome")>
    <StringLength(160)>
    Public Property Nome() As String
        Get
            Return m_Nome
        End Get
        Set(value As String)
            m_Nome = value
        End Set
    End Property
    Private m_Nome As String

    <Required(ErrorMessage:="O Sobrenome é obrigatório")>
    <DisplayName("Sobrenome")>
    <StringLength(160)>
    Public Property Sobrenome() As String
        Get
            Return m_Sobrenome
        End Get
        Set(value As String)
            m_Sobrenome = value
        End Set
    End Property
    Private m_Sobrenome As String

    <Required(ErrorMessage:="O Endereço é obrigatório")>
    <StringLength(70)>
    Public Property Endereco() As String
        Get
            Return m_Endereco
        End Get
        Set(value As String)
            m_Endereco = value
        End Set
    End Property
    Private m_Endereco As String

    <Required(ErrorMessage:="A cidade é obrigatória")>
    <StringLength(40)>
    Public Property Cidade() As String
        Get
            Return m_Cidade
        End Get
        Set(value As String)
            m_Cidade = value
        End Set
    End Property
    Private m_Cidade As String

    <Required(ErrorMessage:="O Estado é obrigatório.")>
    <StringLength(40)>
    Public Property Estado() As String
        Get
            Return m_Estado
        End Get
        Set(value As String)
            m_Estado = value
        End Set
    End Property
    Private m_Estado As String

    <Required(ErrorMessage:="O código Postal é obrigatório")>
    <DisplayName("Código Postal")>
    <StringLength(10)>
    Public Property CodigoPostal() As String
        Get
            Return m_CodigoPostal
        End Get
        Set(value As String)
            m_CodigoPostal = value
        End Set
    End Property
    Private m_CodigoPostal As String

    <Required(ErrorMessage:="O País é obrigatório")>
    <StringLength(40)>
    Public Property Pais() As String
        Get
            Return m_Pais
        End Get
        Set(value As String)
            m_Pais = value
        End Set
    End Property
    Private m_Pais As String

    <StringLength(24)>
    Public Property Telefone() As String
        Get
            Return m_Telefone
        End Get
        Set(value As String)
            m_Telefone = value
        End Set
    End Property
    Private m_Telefone As String

    <Required(ErrorMessage:="O Email é obrigatório")>
    <DisplayName("Email")>
    <RegularExpression("[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,4}", ErrorMessage:="Email inválido.")>
    <DataType(DataType.EmailAddress)>
    Public Property Email() As String
        Get
            Return m_Email
        End Get
        Set(value As String)
            m_Email = value
        End Set
    End Property
    Private m_Email As String

    <ScaffoldColumn(False)>
    Public Property Total() As Decimal
        Get
            Return m_Total
        End Get
        Set(value As Decimal)
            m_Total = value
        End Set
    End Property
    Private m_Total As Decimal

    <ScaffoldColumn(False)>
    Public Property PagamentoTransacaoId() As String
        Get
            Return m_PagamentoTransacaoId
        End Get
        Set(value As String)
            m_PagamentoTransacaoId = value
        End Set
    End Property
    Private m_PagamentoTransacaoId As String

    <ScaffoldColumn(False)>
    Public Property FoiEnviado() As Boolean
        Get
            Return m_FoiEnviado
        End Get
        Set(value As Boolean)
            m_FoiEnviado = value
        End Set
    End Property
    Private m_FoiEnviado As Boolean

    Public Property PedidoDetalhes() As List(Of PedidoDetalhe)
        Get
            Return m_PedidoDetalhes
        End Get
        Set(value As List(Of PedidoDetalhe))
            m_PedidoDetalhes = value
        End Set
    End Property
    Private m_PedidoDetalhes As List(Of PedidoDetalhe)
End Class