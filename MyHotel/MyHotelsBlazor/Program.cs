using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using MyHotelsBlazor.Components;
using MyHotelsBlazor.Sessao;
using RCLAPI;
using RCLAPI.Servicos;
using RCLComum.Servicos;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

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
builder.Services.AddSingleton<ArmazemSessoes>();
builder.Services.AddScoped<ISessaoUtilizador, SessaoWeb>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "MyHotels.Sessao";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.LoginPath = "/conta/entrar";
        options.Events.OnValidatePrincipal = ArmazemSessoes.ValidarCookieAsync;
    });
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapGet("/conta/sair", async (HttpContext http, ArmazemSessoes armazem, IAutenticacaoApi autenticacao) =>
{
    var numero = http.User.FindFirst(Identidade.ClaimSessao)?.Value;
    if (numero is not null && armazem.Remover(numero) is { } sessao)
        await autenticacao.SairAsync(sessao.Tokens.RefreshToken);
    await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.LocalRedirect("~/");
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(
        typeof(RCLComum._Imports).Assembly,
        typeof(RCLAlojamientos._Imports).Assembly,
        typeof(RCLCompras._Imports).Assembly);
app.Run();
