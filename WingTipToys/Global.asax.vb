Imports System.Web.Optimization
Imports System.Data.Entity
Imports WingTipToys.Models
Imports System.Web.Routing

Public Class Global_asax
    Inherits HttpApplication

    Sub Application_Start(sender As Object, e As EventArgs)
        RouteConfig.RegisterRoutes(RouteTable.Routes)
        BundleConfig.RegisterBundles(BundleTable.Bundles)

        ' Inicializa o Banco
        Database.SetInitializer(New ProdutoDatabaseInitializer())

        If Not Roles.RoleExists("Administrator") Then
            Roles.CreateRole("Administrator")
        End If
        If Membership.GetUser("Admin") Is Nothing Then
            Membership.CreateUser("Admin", "Pa$$word123", "admin@wingtiptoys.com")
            Roles.AddUserToRole("Admin", "Administrator")
        End If

        RegisterRoutes(RouteTable.Routes)
    End Sub

    Private Sub RegisterRoutes(ByVal routes As RouteCollection)
        ' Rotas Estáticas (Menu)
        routes.MapPageRoute("HomeRoute", "Home", "~/Default.aspx")
        routes.MapPageRoute("AboutRoute", "About", "~/About.aspx")
        routes.MapPageRoute("ContatoRoute", "Contato", "~/Contact.aspx")
        routes.MapPageRoute("ProdutoListaRoute", "ProdutoLista", "~/ProdutoLista.aspx")

        ' Rotas Dinâmicas (Categoria e Produto)
        routes.MapPageRoute("ProdutosPorCategoriaRoute", "ProdutoLista/{categoriaNome}", "~/ProdutoLista.aspx")

        routes.MapPageRoute("ProdutoPorNomeRoute", "Produto/{produtoNome}", "~/ProdutoDetalhes.aspx")
    End Sub

    Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)
        Dim exc As Exception = Server.GetLastError()

        ' Se for um erro de execução não tratado
        If TypeOf exc Is HttpUnhandledException Then
            If exc.InnerException IsNot Nothing Then
                ' Transfere para a página de erro mantendo os dados da exceção na memória
                Server.Transfer("ErrorPage.aspx?handler=Application_Error%20-%20Global.asax", True)
            End If
        End If
    End Sub

End Class