Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports WingTipToys.Models
Imports WingTipToys.Logic

Public Class SiteMaster
    Inherits MasterPage
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Context.User.IsInRole("Administrator") Then
            adminLink.Visible = True
        End If
    End Sub

    Protected Sub Page_PreRender(sender As Object, e As EventArgs)
        Dim usuariosCarrinho As New CarrinhoActions()
        Dim carrinhoStr As String = String.Format("Cart ({0})", usuariosCarrinho.GetContador())
        carrinhoContador.InnerText = carrinhoStr
    End Sub

    Public Function GetCategorias() As IQueryable(Of Categoria)
        Dim db = New ProdutoContexto()
        Dim consulta As IQueryable(Of Categoria) = db.Categorias
        Return consulta
    End Function
End Class