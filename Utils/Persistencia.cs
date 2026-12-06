using System.Text.Encodings.Web;
using System.Text.Json;
using GerenciadorFrota.Models;

namespace GerenciadorFrota.Utils;

public class Persistencia
{
    // Opções do JSON: indentado (legível) e com acentos preservados.
    private static readonly JsonSerializerOptions Opcoes = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly string _caminho;

    // Mensagem de aviso caso o arquivo esteja ilegível (null = tudo bem).
    public string? Aviso { get; private set; }

    public bool ArquivoExiste => File.Exists(_caminho);

    public Persistencia(string caminho)
    {
        _caminho = caminho;
    }

    public void Salvar(IEnumerable<Veiculo> veiculos)
    {
        // Garante que a pasta exista (o Git não guarda pastas vazias).
        string? pasta = Path.GetDirectoryName(_caminho);
        if (!string.IsNullOrEmpty(pasta))
            Directory.CreateDirectory(pasta);

        string json = JsonSerializer.Serialize(veiculos, Opcoes);
        File.WriteAllText(_caminho, json);
    }

    public List<Veiculo> Carregar()
    {
        // Primeira execução: ainda não existe arquivo, então começa vazio.
        if (!File.Exists(_caminho))
            return new List<Veiculo>();

        try
        {
            string json = File.ReadAllText(_caminho);
            return JsonSerializer.Deserialize<List<Veiculo>>(json) ?? new List<Veiculo>();
        }
        catch (Exception ex)
        {
            // Qualquer falha ao ler o arquivo não pode derrubar o programa.
            // Guardamos uma cópia do arquivo problemático antes que ele seja sobrescrito.
            string copia = _caminho + ".corrompido";
            bool copiou = false;

            try
            {
                File.Copy(_caminho, copia, overwrite: true);
                copiou = true;
            }
            catch (IOException)
            {
                // Sem permissão para copiar: seguimos sem a cópia.
            }

            Aviso = copiou
                ? $"Não foi possível ler os dados salvos ({ex.Message}). " +
                  $"Uma cópia foi guardada em {Path.GetFileName(copia)} e o sistema iniciou vazio."
                : $"Não foi possível ler os dados salvos ({ex.Message}). O sistema iniciou vazio.";

            return new List<Veiculo>();
        }
    }
}