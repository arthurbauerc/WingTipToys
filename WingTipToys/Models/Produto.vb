Imports System.ComponentModel.DataAnnotations

Namespace Models

    Public Class Produto
        <ScaffoldColumn(False)>
        Public Property ProdutoID() As Integer

        <Required, StringLength(100), Display(Name:="Nome")>
        Public Property ProdutoNome() As String

        <Required, StringLength(10000), Display(Name:="Descricao Produto"), DataType(DataType.MultilineText)>
        Public Property Descricao() As String

        Public Property CaminhoImagem() As String

        <Display(Name:="Preco")>
        Public Property PrecoUnitario() As System.Nullable(Of Double)

        Public Property CategoriaID() As System.Nullable(Of Integer)

        Public Overridable Property Categoria() As Categoria

    End Class
End Namespace