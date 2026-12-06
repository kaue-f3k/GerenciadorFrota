using GerenciadorFrota.Models;
using GerenciadorFrota.Utils;

namespace GerenciadorFrota.Services;

public class Frota
{
    private readonly List<Veiculo> _veiculos;
    private readonly Persistencia _persistencia;

    // A Frota RECEBE a persistência e já carrega os dados salvos.
    public Frota(Persistencia persistencia)
    {
        _persistencia = persistencia;
        _veiculos = _persistencia.Carregar();
    }

    // Quem está de fora só consegue LER a lista (não adiciona nem remove).
    public IReadOnlyList<Veiculo> Veiculos => _veiculos;

    public int Quantidade => _veiculos.Count;

    // ----- Propriedades do relatório (calculadas na hora) -----
    public decimal ValorTotalFrota => _veiculos.Sum(v => v.ValorVenal);
    public decimal IpvaTotal => _veiculos.Sum(v => v.CalcularIpva());
    public int QuantidadeIsentos => _veiculos.Count(v => v.IsentoIpva);
    public Veiculo? VeiculoMaisAntigo => _veiculos.OrderBy(v => v.Ano).FirstOrDefault();

    // ----- Operações (salvam automaticamente) -----
    public void Cadastrar(Veiculo veiculo)
    {
        if (veiculo == null)
            throw new ArgumentNullException(nameof(veiculo));

        if (BuscarPorPlaca(veiculo.Placa) != null)
            throw new InvalidOperationException(
                $"Já existe um veículo cadastrado com a placa {veiculo.Placa}.");

        _veiculos.Add(veiculo);
        _persistencia.Salvar(_veiculos);
    }

    public bool Remover(string placa)
    {
        var veiculo = BuscarPorPlaca(placa);

        if (veiculo == null)
            return false;

        _veiculos.Remove(veiculo);
        _persistencia.Salvar(_veiculos);
        return true;
    }

    // Busca EXATA por placa. Devolve null se não encontrar.
    public Veiculo? BuscarPorPlaca(string placa)
    {
        string normalizada = Veiculo.NormalizarPlaca(placa);
        return _veiculos.FirstOrDefault(v => v.Placa == normalizada);
    }

    // Busca PARCIAL por modelo ou placa. Devolve lista vazia se não achar nada.
    public List<Veiculo> Buscar(string termo)
    {
        if (string.IsNullOrWhiteSpace(termo))
            return new List<Veiculo>();

        string textoModelo = termo.Trim();
        string textoPlaca = textoModelo.Replace("-", "").Replace(" ", "");

        return _veiculos
            .Where(v =>
                v.Modelo.Contains(textoModelo, StringComparison.OrdinalIgnoreCase) ||
                (textoPlaca.Length > 0 &&
                 v.Placa.Contains(textoPlaca, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }
}