Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Web
Imports WingTipToys.Models

Namespace Logic

    Public Class CarrinhoActions
        Public Property CarrinhoId() As String
            Get
                Return m_CarrinhoId
            End Get
            Set(value As String)
                m_CarrinhoId = value
            End Set
        End Property
        Private m_CarrinhoId As String

        Private _db As New ProdutoContexto()

        Public Const CarrinhoSessaoChave As String = "CarrinhoId"

        Public Sub IncluirNoCarrinho(id As Integer)
            ' Retorna o produto do banco de dados
            CarrinhoId = GetCarrinhoId()

            Dim carrinhoItem = _db.CarrinhoItens.SingleOrDefault(Function(c) c.CarrinhoId = CarrinhoId AndAlso c.ProdutoId = id)
            If carrinhoItem Is Nothing Then
                ' Cria um novo item no carrinho se não existir
                carrinhoItem = New CarrinhoItem() With {
                    .ItemId = Guid.NewGuid().ToString(),
                    .ProdutoId = id,
                    .CarrinhoId = CarrinhoId,
                    .Produto = _db.Produtos.SingleOrDefault(Function(p) p.ProdutoID = id),
                    .Quantidade = 1,
                    .DataCriacao = DateTime.Now
                }
                _db.CarrinhoItens.Add(carrinhoItem)
            Else
                ' se o item não existe acrescenta um unidade
                carrinhoItem.Quantidade += 1
            End If
            _db.SaveChanges()
        End Sub

        Public Function GetCarrinhoId() As String
            If HttpContext.Current.Session(CarrinhoSessaoChave) Is Nothing Then
                If Not String.IsNullOrWhiteSpace(HttpContext.Current.User.Identity.Name) Then
                    HttpContext.Current.Session(CarrinhoSessaoChave) = HttpContext.Current.User.Identity.Name
                Else
                    ' Gera um novo GUID aleatorio usado usando a classe System.Guid
                    Dim tempCartId As Guid = Guid.NewGuid()
                    HttpContext.Current.Session(CarrinhoSessaoChave) = tempCartId.ToString()
                End If
            End If
            Return HttpContext.Current.Session(CarrinhoSessaoChave).ToString()
        End Function

        Public Function GetCarrinhoItems() As List(Of CarrinhoItem)
            CarrinhoId = GetCarrinhoId()
            Return _db.CarrinhoItens.Where(Function(c) c.CarrinhoId = CarrinhoId).ToList()
        End Function


        Public Function GetTotal() As Decimal
            CarrinhoId = GetCarrinhoId()
            ' Multiplica o preço pela quantidade do produto para obter
            ' o preço atual dos produtos no carrinho
            ' soma todos os totaisl para obter o total do carrinho
            Dim total As System.Nullable(Of Decimal) = Decimal.Zero

            total = CType((From carrinhoItens In _db.CarrinhoItens
                           Where carrinhoItens.CarrinhoId = CarrinhoId
                           Select CType(carrinhoItens.Quantidade, System.Nullable(Of Integer)) _
                           * carrinhoItens.Produto.PrecoUnitario).Sum(), System.Nullable(Of Decimal))

            Return If(total, Decimal.Zero)
        End Function
        Public Function GetCarrinho(context As HttpContext) As CarrinhoActions
            Dim carrinho = New CarrinhoActions()
            carrinho.CarrinhoId = carrinho.GetCarrinhoId()
            Return carrinho
        End Function

        Public Sub AtualizaCarrinhoBD(carrinhoId As String, CarrinhoItemAtualiza As CarrinhoAtualiza())
            Using db = New ProdutoContexto()
                Try
                    Dim CartItemCount As Integer = CarrinhoItemAtualiza.Count()
                    Dim myCart As List(Of CarrinhoItem) = GetCarrinhoItems()
                    For Each carrinhoItem In myCart
                        ' Itera através de todas aslinhas na lista de carrinho
                        For i As Integer = 0 To CartItemCount - 1
                            If carrinhoItem.Produto.ProdutoID = CarrinhoItemAtualiza(i).ProdutoId Then
                                If CarrinhoItemAtualiza(i).QuantidadeComprada < 1 OrElse CarrinhoItemAtualiza(i).RemoveItem = True Then
                                    RemoveItem(carrinhoId, carrinhoItem.ProdutoId)
                                Else
                                    UpdateItem(carrinhoId, carrinhoItem.ProdutoId, CarrinhoItemAtualiza(i).QuantidadeComprada)
                                End If
                            End If
                        Next
                    Next
                Catch exp As Exception
                    Throw New Exception("ERRO: Não foi possível atualizar o Banco de dados - " + exp.Message.ToString(), exp)
                End Try
            End Using
        End Sub

        Public Sub RemoveItem(removeCarrinhoID As String, removeProdutoID As Integer)
            Using db = New ProdutoContexto()
                Try
                    Dim meuItem = (From c In db.CarrinhoItens
                                   Where c.CarrinhoId = removeCarrinhoID _
                                   AndAlso c.Produto.ProdutoID = removeProdutoID).FirstOrDefault()

                    If meuItem IsNot Nothing Then
                        ' db.DeleteObject(meuItem);
                        db.CarrinhoItens.Remove(meuItem)
                        db.SaveChanges()
                    End If
                Catch exp As Exception
                    Throw New Exception("ERROR: Não foi possível Remover o Item do Carrinho - " + exp.Message.ToString(), exp)
                End Try
            End Using
        End Sub

        Public Sub UpdateItem(atualizaCarrinhoID As String, atualizaProdutoID As Integer, quantidade As Integer)
            Using db = New ProdutoContexto()
                Try
                    Dim meuItem = (From c In db.CarrinhoItens Where c.CarrinhoId = atualizaCarrinhoID AndAlso c.Produto.ProdutoID = atualizaProdutoID).FirstOrDefault()
                    If meuItem IsNot Nothing Then
                        meuItem.Quantidade = quantidade
                        db.SaveChanges()
                    End If
                Catch exp As Exception
                    Throw New Exception("ERROR: Não foi possível atualizar o item do carrinho - " & exp.Message.ToString(), exp)
                End Try
            End Using
        End Sub

        Public Sub CarrinhoVazio()
            CarrinhoId = GetCarrinhoId()
            Dim carrinhoItens = _db.CarrinhoItens.Where(Function(c) c.CarrinhoId = CarrinhoId)
            For Each carrinhoItem In carrinhoItens
                _db.CarrinhoItens.Remove(carrinhoItem)
            Next
            ' Salva as mudanças
            _db.SaveChanges()
        End Sub

        Public Function GetContador() As Integer
            CarrinhoId = GetCarrinhoId()
            ' Obtem a contagem de cada item no carrinho e as soma
            Dim contador As System.Nullable(Of Integer) = (From carrinhoItems In _db.CarrinhoItens
                                                           Where carrinhoItems.CarrinhoId = CarrinhoId
                                                           Select CType(carrinhoItems.Quantidade, System.Nullable(Of Integer))).Sum()
            ' Retorna 0 se todas as entradas forem nulas
            Return If(contador, 0)
        End Function

        Public Structure CarrinhoAtualiza
            Public ProdutoId As Integer
            Public QuantidadeComprada As Integer
            Public RemoveItem As Boolean
        End Structure

        Public Sub MigrateCart(carrinhoId As String, userName As String)
            Dim carrinhoCompras = _db.CarrinhoItens.Where(Function(c) c.CarrinhoId = carrinhoId)

            For Each item As CarrinhoItem In carrinhoCompras
                item.CarrinhoId = userName
            Next

            ' Salva as alterações no banco (troca o GUID pelo Nome do Usuário)
            _db.SaveChanges()

            ' Atualiza a sessão para garantir
            HttpContext.Current.Session(CarrinhoSessaoChave) = userName
        End Sub
    End Class
End Namespace