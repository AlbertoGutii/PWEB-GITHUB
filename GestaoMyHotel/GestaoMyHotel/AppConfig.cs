namespace GestaoMyHotel;

// Os textos fixos da aplicação, num só sítio: nome da loja, morada e contactos.
// A classe é static: não se criam objetos dela, usa-se diretamente, como em
// AppConfig.tituloHomePage (numa página Razor: @AppConfig.tituloHomePage).
// Está no namespace GestaoMyHotel, a raiz do projeto, que o _Imports.razor já inclui:
// por isso fica disponível em todos os componentes sem nenhum @using a mais.
public static class AppConfig
{
    // Em cada campo:
    //   static   = pertence à classe, não a um objeto;
    //   readonly = o valor é dado aqui e não pode ser alterado depois.

    // O nome da loja. Aparece no topo do menu (ficha 5).
    public static readonly string tituloHomePage = "MyHotels | Gestão";

    // A morada da loja, mostrada na página Sobre (ficha 5).
    public static readonly string enderecoHome = "Coimbra, Portugal";

    // O email de contacto.
    public static readonly string mail = "contacto@myhotels.pt";

    // O telefone de contacto.
    public static readonly string telefone = "236950950";
}