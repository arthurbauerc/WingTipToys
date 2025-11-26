Imports WingTipToys.Logic

Public Class ErrorPage
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim generalErrorMsg As String = "Ocorreu um problema na aplicação. Tente novamente."
        Dim httpErrorMsg As String = "Página não encontrada (Erro 404)."
        Dim unhandledErrorMsg As String = "O erro não foi tratado pelo código."


        FriendlyErrorMsg.Text = generalErrorMsg


        Dim handlerName As String = Request.QueryString("handler")
        If handlerName Is Nothing Then handlerName = "Error Page"

        Dim errorMsgType As String = Request.QueryString("msg")


        Dim ex As Exception = Server.GetLastError()


        If errorMsgType = "404" Then
            ex = New HttpException(404, httpErrorMsg, ex)
            FriendlyErrorMsg.Text = httpErrorMsg
        End If


        If ex Is Nothing Then
            ex = New Exception(unhandledErrorMsg)
        End If

        If Request.IsLocal Then
            DetailedErrorPanel.Visible = True
            ErrorDetailedMsg.Text = ex.Message
            ErrorHandler.Text = handlerName

            If ex.InnerException IsNot Nothing Then
                InnerMessage.Text = ex.GetType().ToString() + "<br/>" + ex.InnerException.Message
                InnerTrace.Text = ex.InnerException.StackTrace
            Else
                InnerMessage.Text = ex.GetType().ToString()
                If ex.StackTrace IsNot Nothing Then
                    InnerTrace.Text = ex.StackTrace.ToString().TrimStart()
                End If
            End If
        End If


        ExceptionUtility.LogException(ex, handlerName)


        Server.ClearError()
    End Sub
End Class