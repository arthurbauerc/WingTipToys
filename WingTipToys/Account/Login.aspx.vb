Imports System.Web
Imports System.Web.UI
Imports WingTipToys.Logic

Public Class Login
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ' Se houver Url de retorno, mantém ela
        Dim returnUrl = Request.QueryString("ReturnUrl")
        If Not String.IsNullOrEmpty(returnUrl) Then
            LoginCtrl.DestinationPageUrl = returnUrl
        End If
    End Sub

    ' Esse evento roda assim que o usuário acerta a senha
    Protected Sub LoginCtrl_LoggedIn(sender As Object, e As EventArgs)
        Dim usuarioCarrinhoCompras As New CarrinhoActions()
        Dim carrinhoId As String = usuarioCarrinhoCompras.GetCarrinhoId()

        ' Chama o método que junta o carrinho anônimo com o do usuário
        usuarioCarrinhoCompras.MigrateCart(carrinhoId, User.Identity.Name)
    End Sub
End Class