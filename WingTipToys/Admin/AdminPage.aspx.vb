Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports WingTipToys.Models
Imports WingTipToys.Logic

Public Class AdminPage
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim produtoAction As String = Request.QueryString("ProdutoAction")
        If produtoAction = "add" Then
            LabelAddStatus.Text = "Produto Incluído!"
        End If

        If produtoAction = "remove" Then
            LabelRemoveStatus.Text = "Produto removido!"
        End If
    End Sub

    Protected Sub AddProductButton_Click(sender As Object, e As EventArgs) Handles AddProdutoButton.Click
        Try
            Dim fileOK As Boolean = False
            Dim path As String = Server.MapPath("~/Catalog/Images/")

            If ProdutoImagem Is Nothing Then
                LabelAddStatus.Text = "ERRO CRÍTICO: O controle ProdutoImagem não foi encontrado (está Nothing)."
                Return
            End If

            If ProdutoImagem.HasFile Then
                Dim fileExtension As String = System.IO.Path.GetExtension(ProdutoImagem.FileName).ToLower()
                Dim allowedExtensions As String() = {".gif", ".png", ".jpeg", ".jpg"}
                For i As Integer = 0 To allowedExtensions.Length - 1
                    If fileExtension = allowedExtensions(i) Then
                        fileOK = True
                    End If
                Next
            End If

            If fileOK Then
                Try
                    ProdutoImagem.PostedFile.SaveAs(path + ProdutoImagem.FileName)
                    ProdutoImagem.PostedFile.SaveAs(path + "Thumbs/" + ProdutoImagem.FileName)
                Catch ex As Exception
                    LabelAddStatus.Text = "Erro ao salvar arquivo: " & ex.Message
                    Return
                End Try

                Dim produtos As New AddProdutos()

                Dim preco As String = AddProdutoPreco.Text
                preco = preco.Replace(".", ",")

                Dim addSucesso As Boolean = produtos.AddProduto(AddProdutoNome.Text, AddProdutoDescricao.Text, preco, DropDownAddCategory.SelectedValue, ProdutoImagem.FileName)

                If addSucesso Then
                    Dim pageUrl As String = Request.Url.AbsoluteUri
                    If pageUrl.Contains("?") Then pageUrl = pageUrl.Substring(0, pageUrl.IndexOf("?"))
                    Response.Redirect(pageUrl + "?ProdutoAction=add", False)
                    Context.ApplicationInstance.CompleteRequest()
                Else
                    LabelAddStatus.Text = "Erro ao incluir no banco de dados."
                End If
            Else
                LabelAddStatus.Text = "Tipo de arquivo não permitido ou nenhuma imagem selecionada."
            End If

        Catch ex As Exception
            LabelAddStatus.Text = "ERRO FATAL: " & ex.Message
            If ex.InnerException IsNot Nothing Then
                LabelAddStatus.Text &= " | Detalhe: " & ex.InnerException.Message
            End If
        End Try
    End Sub

    Public Function GetCategorias() As IQueryable(Of Categoria)
        Dim db = New ProdutoContexto()
        Dim query As IQueryable(Of Categoria) = db.Categorias
        Return query
    End Function

    Public Function GetProdutos() As IQueryable(Of Produto)
        Dim db = New ProdutoContexto()
        Dim query As IQueryable(Of Produto) = db.Produtos
        Return query
    End Function

    Protected Sub RemoveProdutoButton_Click(sender As Object, e As EventArgs) Handles RemoveProdutoButton.Click
        Dim db = New ProdutoContexto()
        ' Correção de segurança: Verificar se tem algo selecionado
        If DropDownRemoveProduto.SelectedValue IsNot Nothing AndAlso DropDownRemoveProduto.SelectedValue <> "" Then
            Dim produtoId As Integer = Convert.ToInt16(DropDownRemoveProduto.SelectedValue)
            Dim myItem = (From c In db.Produtos Where c.ProdutoID = produtoId Select c).FirstOrDefault()
            If myItem IsNot Nothing Then
                db.Produtos.Remove(myItem)
                db.SaveChanges()

                ' recarrega a página
                Dim pageUrl As String = Request.Url.AbsoluteUri.Substring(0, Request.Url.AbsoluteUri.Count() - Request.Url.Query.Count())
                Response.Redirect(pageUrl + "?ProdutoAction=remove")
            Else
                LabelRemoveStatus.Text = "Não foi possível localizar o produto."
            End If
        Else
            LabelRemoveStatus.Text = "Nenhum produto selecionado."
        End If
    End Sub

End Class