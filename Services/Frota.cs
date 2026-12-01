using GerenciadorFrota.Models;

namespace GerenciadorFrota.Services;

public class Frota
{
    // A lista fica PRIVADA: ninguém de fora mexe nela diretamente.
    private readonly List<Veiculo> _veiculos = new();

    // Quem está de fora só consegue LER a lista (não adiciona nem remove).
    public IReadOnlyList<Veiculo> Veiculos => _veiculos;

    public int Quantidade => _veiculos.Count;

    // ----- Propriedades do relatório (calculadas na hora) -----
    public decimal ValorTotalFrota => _veiculos.Sum(v => v.ValorVenal);
    public decimal IpvaTotal => _veiculos.Sum(v => v.CalcularIpva());
    public int QuantidadeIsentos => _veiculos.Count(v => v.IsentoIpva);
    public Veiculo? VeiculoMaisAntigo => _veiculos.OrderBy(v => v.Ano).FirstOrDefault();

    // ----- Operações -----
    public void Cadastrar(Veiculo veiculo)
    {
        if (veiculo == null)
            throw new ArgumentNullException(nameof(veiculo));

        if (BuscarPorPlaca(veiculo.Placa) != null)
            throw new InvalidOperationException(
                $"Já existe um veículo cadastrado com a placa {veiculo.Placa}.");

        _veiculos.Add(veiculo);
    }

    public bool Remover(string placa)
    {
        var veiculo = BuscarPorPlaca(placa);

        if (veiculo == null)
            return false;

        _veiculos.Remove(veiculo);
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