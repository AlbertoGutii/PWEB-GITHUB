namespace RCLAPI.Servicos;

// Guardar pequenos dados NO DISPOSITIVO do cliente (no localStorage do browser).
// O localStorage também existe dentro da app MAUI (o BlazorWebView é um browser),
// por isso a mesma classe serve a Web e o MAUI.
// Só para dados que não são segredo, como os identificadores dos favoritos.
// O token de login NUNCA vai para aqui (aula B).
public interface IArmazenamentoLocal
{
    // Lê o valor guardado com esta chave, ou default (null) se não houver nada.
    Task<T?> LerAsync<T>(string chave);

    Task GuardarAsync<T>(string chave, T valor);

    Task ApagarAsync(string chave);
}
