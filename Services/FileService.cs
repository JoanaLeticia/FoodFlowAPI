using Microsoft.AspNetCore.Hosting;

namespace FoodFlowApi.Services;

public interface IFileService
{
    Task<string> SalvarArquivo(byte[] conteudo, string nomeOriginal);
    void DeletarArquivo(string nomeArquivo);
}

public class FileService : IFileService
{
    private readonly IWebHostEnvironment _env;
    private readonly string _pathUpload;

    public FileService(IWebHostEnvironment env)
    {
        _env = env;
        // Salva na pasta wwwroot/images/itemcardapio
        _pathUpload = Path.Combine(_env.WebRootPath, "images", "itemcardapio");
        
        if (!Directory.Exists(_pathUpload))
            Directory.CreateDirectory(_pathUpload);
    }

    public async Task<string> SalvarArquivo(byte[] conteudo, string nomeOriginal)
    {
        string extensao = Path.GetExtension(nomeOriginal);
        string novoNome = $"{Guid.NewGuid()}{extensao}";
        string caminhoCompleto = Path.Combine(_pathUpload, novoNome);

        await File.WriteAllBytesAsync(caminhoCompleto, conteudo);
        return novoNome;
    }

    public void DeletarArquivo(string nomeArquivo)
    {
        string caminho = Path.Combine(_pathUpload, nomeArquivo);
        if (File.Exists(caminho)) File.Delete(caminho);
    }
}