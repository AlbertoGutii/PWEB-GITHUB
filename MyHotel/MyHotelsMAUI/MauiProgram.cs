using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;
using MyHotelsMAUI.Sessao;
using RCLAPI;
using RCLAPI.Servicos;
using RCLComum.Servicos;

namespace MyHotelsMAUI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>().ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

            builder.Services.AddMauiBlazorWebView();
            builder.Services.AddHttpClient(AppConfig.ApiClientName, client =>
            {
                client.BaseAddress = new Uri(AppConfig.ApiUrl);
                client.DefaultRequestHeaders.Add(AppConfig.DevTunnelHeader, "true");
                client.Timeout = TimeSpan.FromSeconds(15);
            });

            builder.Services.AddScoped<ICategoriasApi, CategoriasApi>();
            builder.Services.AddScoped<IProdutosApi, ProdutosApi>();
            builder.Services.AddScoped<IMyHotelsApi, MyHotelsApi>();

            builder.Services.AddScoped<IArmazenamentoLocal, ArmazenamentoLocal>();
            builder.Services.AddScoped<FavoritosLocais>();
            builder.Services.AddScoped<CarrinhoLocal>();
            builder.Services.AddScoped<IFavoritosApi, FavoritosApi>();
            builder.Services.AddScoped<IFavoritosAlojamentosApi, FavoritosAlojamentosApi>();
            builder.Services.AddScoped<IFavoritosAlojamentosEstado, FavoritosAlojamentosEstado>();
            builder.Services.AddScoped<ICarrinhoApi, CarrinhoApi>();
            builder.Services.AddScoped<IFavoritosEstado, FavoritosEstado>();
            builder.Services.AddScoped<ICarrinhoEstado, CarrinhoEstado>();
            builder.Services.AddScoped<INotificacoes, ServicoNotificacoes>();

            builder.Services.AddScoped<IAutenticacaoApi, AutenticacaoApi>();
            builder.Services.AddScoped<IContaApi, ContaApi>();
            builder.Services.AddScoped<IEncomendasApi, EncomendasApi>();

            builder.Services.AddScoped<SessaoMaui>();
            builder.Services.AddScoped<ISessaoUtilizador>(servicos => servicos.GetRequiredService<SessaoMaui>());
            builder.Services.AddScoped<AuthenticationStateProvider, EstadoAutenticacaoMaui>();
            builder.Services.AddAuthorizationCore();
            builder.Services.AddCascadingAuthenticationState();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif
            return builder.Build();
        }
    }
}