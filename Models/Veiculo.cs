using System.Text.RegularExpressions;
using System.Text.Json.Serialization;

namespace GerenciadorFrota.Models;

public class Veiculo
{
    // Regras DIDÁTICAS do IPVA. Cada estado tem a sua; ajuste aqui se necessário.
    public const decimal AliquotaIpva = 0.04m;   // 4% do valor venal
    public const int IdadeIsencaoIpva = 20;      // 20 anos ou mais = isento

    private const int AnoMinimo = 1900;

    // Expressão regular que aceita placa antiga (ABC1234) e Mercosul (ABC1D23).
    private static readonly Regex PadraoPlaca = new(@"^[A-Z]{3}[0-9][A-Z0-9][0-9]{2}$");

    // Leitura livre, alteração só de dentro da classe.
    public string Modelo { get; private set; }
    public string Placa { get; private set; }
    public int Ano { get; private set; }
    public decimal ValorVenal { get; private set; }

    // Propriedades calculadas (não armazenam valor).
    [JsonIgnore]
    public int Idade => Math.Max(0, DateTime.Now.Year - Ano);

    [JsonIgnore]
    public bool IsentoIpva => Idade >= IdadeIsencaoIpva;

    public Veiculo(string modelo, string placa, int ano, decimal valorVenal)
    {
        if (string.IsNullOrWhiteSpace(modelo))
            throw new ArgumentException("O modelo não pode ser vazio.");

        if (ano < AnoMinimo || ano > DateTime.Now.Year + 1)
            throw new ArgumentException(
                $"Ano inválido. Informe um valor entre {AnoMinimo} e {DateTime.Now.Year + 1}.");

        if (valorVenal <= 0)
            throw new ArgumentException("O valor venal deve ser maior que zero.");

        Modelo = modelo.Trim();
        Placa = NormalizarPlaca(placa);
        Ano = ano;
        ValorVenal = valorVenal;
    }

    public decimal CalcularIpva()
    {
        if (IsentoIpva)
            return 0m;

        return ValorVenal * AliquotaIpva;
    }

    // Método estático: pertence à classe, não a um objeto específico.
    // Padroniza a placa (sem hífen, maiúscula) e valida o formato.
    public static string NormalizarPlaca(string placa)
    {
        if (string.IsNullOrWhiteSpace(placa))
            throw new ArgumentException("A placa não pode ser vazia.");

        string limpa = placa.Replace("-", "").Replace(" ", "").ToUpper();

        if (!PadraoPlaca.IsMatch(limpa))
            throw new ArgumentException("Placa inválida. Use o formato ABC-1234 ou ABC1D23.");

        return limpa;
    }
}