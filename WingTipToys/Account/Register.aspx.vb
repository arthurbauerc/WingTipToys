Imports WingTipToys.Logic

Public Class Register
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
    End Sub

    Protected Sub RegisterUser_CreatedUser(sender As Object, e As EventArgs)
        ' Roda quando o usuário acaba de criar a conta
        Dim usuarioCarrinhoCompras As New CarrinhoActions()
        Dim carrinhoId As String = usuarioCarrinhoCompras.GetCarrinhoId()

        ' Pega o nome do usuário recém criado
        Dim userName As String = RegisterUser.UserName

        usuarioCarrinhoCompras.MigrateCart(carrinhoId, userName)
    End Sub
End Class