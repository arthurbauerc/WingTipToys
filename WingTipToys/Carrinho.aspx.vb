
Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports WingTipToys.Logic
Imports WingTipToys.Models
Imports System.Collections.Specialized
Imports System.Collections
Imports System.Web.ModelBinding
Public Class Carrinho
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim usuarioCarrinhoCompra As New CarrinhoActions()
        Dim TotalCarrinho As Decimal = 0
        TotalCarrinho = usuarioCarrinhoCompra.GetTotal()
        If TotalCarrinho > 0 Then
            ' exibe o  Total.
            lblTotal.Text = [String].Format("{0:c}", TotalCarrinho)
        Else
            LabelTotalText.Text = ""
            lblTotal.Text = ""
            CarrinhoTitulo.InnerText = "O carrinho de compras esta vazio"
        End If
    End Sub

    Public Function GetCarrinhoItens() As List(Of CarrinhoItem)
        Dim actions As New CarrinhoActions()
        Return actions.GetCarrinhoItems()
    End Function

    Public Function AtualizaItensCarrinho() As List(Of CarrinhoItem)
        Dim usuariosCarrinho As New CarrinhoActions()
        Dim carrinhoId As String = usuariosCarrinho.GetCarrinhoId()

        Dim carrinhoAtualiza As CarrinhoActions.CarrinhoAtualiza() = New CarrinhoActions.CarrinhoAtualiza(CarrinhoLista.Rows.Count - 1) {}

        For i As Integer = 0 To CarrinhoLista.Rows.Count - 1
            carrinhoAtualiza(i) = New CarrinhoActions.CarrinhoAtualiza()

            Dim rowValues As IOrderedDictionary = New OrderedDictionary()
            rowValues = GetValues(CarrinhoLista.Rows(i))
            carrinhoAtualiza(i).ProdutoId = Convert.ToInt32(rowValues("ProdutoID"))

            Dim cbRemove As CheckBox = DirectCast(CarrinhoLista.Rows(i).FindControl("Remover"), CheckBox)
            carrinhoAtualiza(i).RemoveItem = cbRemove.Checked

            Dim quantidadeTextBox As New TextBox()
            quantidadeTextBox = DirectCast(CarrinhoLista.Rows(i).FindControl("QuantidadeComprada"), TextBox)
            carrinhoAtualiza(i).QuantidadeComprada = Convert.ToInt16(quantidadeTextBox.Text.ToString())
        Next

        usuariosCarrinho.AtualizaCarrinhoBD(carrinhoId, carrinhoAtualiza)
        CarrinhoLista.DataBind()
        lblTotal.Text = [String].Format("{0:c}", usuariosCarrinho.GetTotal())
        Return usuariosCarrinho.GetCarrinhoItems()
    End Function

    Public Shared Function GetValues(row As GridViewRow) As IOrderedDictionary
        Dim values As IOrderedDictionary = New OrderedDictionary()
        For Each cell As DataControlFieldCell In row.Cells
            If cell.Visible Then
                ' Extrai os valores da celula
                cell.ContainingField.ExtractValuesFromCell(values, cell, row.RowState, True)
            End If
        Next
        Return values
    End Function

    Protected Sub btnAtualizar_Click(sender As Object, e As EventArgs) Handles btnAtualizar.Click
        AtualizaItensCarrinho()
    End Sub

End Class