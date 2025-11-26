Imports System.Collections.Generic
Imports System.Data.Entity

Namespace Models

    Public Class ProdutoDatabaseInitializer
        Inherits DropCreateDatabaseIfModelChanges(Of ProdutoContexto)

        Protected Overrides Sub Seed(context As ProdutoContexto)
            GetCategorias().ForEach(Function(c) context.Categorias.Add(c))
            GetProdutos().ForEach(Function(p) context.Produtos.Add(p))
        End Sub

        Private Shared Function GetCategorias() As List(Of Categoria)

            Dim categorias = New List(Of Categoria)() From
                             {
                                New Categoria() With {.CategoriaID = 1, .CategoriaNome = "Carros"
                                },
                                New Categoria() With {.CategoriaID = 2, .CategoriaNome = "Aeronaves"
                                },
                                New Categoria() With {.CategoriaID = 3, .CategoriaNome = "Caminhões"
                                },
                                New Categoria() With {.CategoriaID = 4, .CategoriaNome = "Barcos"
                                },
                                New Categoria() With {.CategoriaID = 5, .CategoriaNome = "Foguetes"
                            }
            }
            Return categorias
        End Function

        Private Shared Function GetProdutos() As List(Of Produto)
            Dim produtos = New List(Of Produto)() From {
                New Produto() With {
                    .ProdutoID = 1,
                    .ProdutoNome = "Convertible Car",
                    .Descricao = "This convertible car is fast! The engine is powered by a neutrino based battery (not included)." + "Power it up and let it go!",
                    .CaminhoImagem = "carconvert.png",
                    .PrecoUnitario = 22.5,
                    .CategoriaID = 1
                },
                New Produto() With {
                    .ProdutoID = 2,
                    .ProdutoNome = "Old-time Car",
                    .Descricao = "There's nothing old about this toy car, except it's looks. Compatible with other old toy cars.",
                    .CaminhoImagem = "carearly.png",
                    .PrecoUnitario = 15.95,
                    .CategoriaID = 1
                },
                New Produto() With {
                    .ProdutoID = 3,
                    .ProdutoNome = "Fast Car",
                    .Descricao = "Yes this car is fast, but it also floats in water.",
                    .CaminhoImagem = "carfast.png",
                    .PrecoUnitario = 32.99,
                    .CategoriaID = 1
                },
                New Produto() With {
                    .ProdutoID = 4,
                    .ProdutoNome = "Super Fast Car",
                    .Descricao = "Use this super fast car to entertain guests. Lights and doors work!",
                    .CaminhoImagem = "carfaster.png",
                    .PrecoUnitario = 8.95,
                    .CategoriaID = 1
                },
                New Produto() With {
                    .ProdutoID = 5,
                    .ProdutoNome = "Old Style Racer",
                    .Descricao = "This old style racer can fly (with user assistance). Gravity controls flight duration." + "No batteries required.",
                    .CaminhoImagem = "carracer.png",
                    .PrecoUnitario = 34.95,
                    .CategoriaID = 1
                },
                New Produto() With {
                    .ProdutoID = 6,
                    .ProdutoNome = "Ace Plane",
                    .Descricao = "Authentic airplane toy. Features realistic color and details.",
                    .CaminhoImagem = "planeace.png",
                    .PrecoUnitario = 95.0,
                    .CategoriaID = 2
                },
                New Produto() With {
                    .ProdutoID = 7,
                    .ProdutoNome = "Glider",
                    .Descricao = "This fun glider is made from real balsa wood. Some assembly required.",
                    .CaminhoImagem = "planeglider.png",
                    .PrecoUnitario = 4.95,
                    .CategoriaID = 2
                },
                New Produto() With {
                    .ProdutoID = 8,
                    .ProdutoNome = "Paper Plane",
                    .Descricao = "This paper plane is like no other paper plane. Some folding required.",
                    .CaminhoImagem = "planepaper.png",
                    .PrecoUnitario = 2.95,
                    .CategoriaID = 2
                },
                New Produto() With {
                    .ProdutoID = 9,
                    .ProdutoNome = "Propeller Plane",
                    .Descricao = "Rubber band powered plane features two wheels.",
                    .CaminhoImagem = "planeprop.png",
                    .PrecoUnitario = 32.95,
                    .CategoriaID = 2
                },
                New Produto() With {
                    .ProdutoID = 10,
                    .ProdutoNome = "Early Truck",
                    .Descricao = "This toy truck has a real gas powered engine. Requires regular tune ups.",
                    .CaminhoImagem = "truckearly.png",
                    .PrecoUnitario = 15.0,
                    .CategoriaID = 3
                },
                New Produto() With {
                    .ProdutoID = 11,
                    .ProdutoNome = "Fire Truck",
                    .Descricao = "You will have endless fun with this one quarter sized fire truck.",
                    .CaminhoImagem = "truckfire.png",
                    .PrecoUnitario = 26.0,
                    .CategoriaID = 3
                },
                New Produto() With {
                    .ProdutoID = 12,
                    .ProdutoNome = "Big Truck",
                    .Descricao = "This fun toy truck can be used to tow other trucks that are not as big.",
                    .CaminhoImagem = "truckbig.png",
                    .PrecoUnitario = 29.0,
                    .CategoriaID = 3
                },
                New Produto() With {
                    .ProdutoID = 13,
                    .ProdutoNome = "Big Ship",
                    .Descricao = "Is it a boat or a ship. Let this floating vehicle decide by using its " + "artifically intelligent computer brain!",
                    .CaminhoImagem = "boatbig.png",
                    .PrecoUnitario = 95.0,
                    .CategoriaID = 4
                },
                New Produto() With {
                    .ProdutoID = 14,
                    .ProdutoNome = "Paper Boat",
                    .Descricao = "Floating fun for all! This toy boat can be assembled in seconds. Floats for minutes!" + "Some folding required.",
                    .CaminhoImagem = "boatpaper.png",
                    .PrecoUnitario = 4.95,
                    .CategoriaID = 4
                },
                New Produto() With {
                    .ProdutoID = 15,
                    .ProdutoNome = "Sail Boat",
                    .Descricao = "Put this fun toy sail boat in the water and let it go!",
                    .CaminhoImagem = "boatsail.png",
                    .PrecoUnitario = 42.95,
                    .CategoriaID = 4
                },
                New Produto() With {
                    .ProdutoID = 16,
                    .ProdutoNome = "Rocket",
                    .Descricao = "This fun rocket will travel up to a height of 200 feet.",
                    .CaminhoImagem = "rocket.png",
                    .PrecoUnitario = 122.95,
                    .CategoriaID = 5
                }
            }

            Return produtos
        End Function
    End Class
End Namespace