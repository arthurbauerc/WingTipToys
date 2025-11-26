Imports System.Collections.Generic
Imports System.ComponentModel.DataAnnotations

Namespace Models
    Public Class Categoria

        <ScaffoldColumn(False)>
        Public Property CategoriaID() As Integer

        <Required, StringLength(100), Display(Name:="Nome")>
        Public Property CategoriaNome() As String

        <Display(Name:="Descricao Produto")>
        Public Property Descricao() As String

        Public Overridable Property Produtos() As ICollection(Of Produto)
    End Class
End Namespace