Imports System.Collections.Generic
Imports System.Linq
Imports System.Web
Imports WingTipToys.Models

Namespace Logic
    Public Class AddProdutos

        Public Function AddProduto(ProdutoNome As String, ProdutoDesc As String, ProdutoPreco As String, ProdutoCategoria As String, ProdutoImagemPath As String) As Boolean
            Dim meuProduto = New Produto()
            meuProduto.ProdutoNome = ProdutoNome
            meuProduto.Descricao = ProdutoDesc
            meuProduto.PrecoUnitario = Convert.ToDouble(ProdutoPreco)
            meuProduto.CaminhoImagem = ProdutoImagemPath
            meuProduto.CategoriaID = Convert.ToInt32(ProdutoCategoria)

            ' Pega o contexto
            Dim _db As New ProdutoContexto()

            ' Inclui o produto no DB.
            _db.Produtos.Add(meuProduto)
            _db.SaveChanges()

            Return True
        End Function

    End Class
End Namespace