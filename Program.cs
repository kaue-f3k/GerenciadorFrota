using System.Globalization;
using GerenciadorFrota.Models;

// Garante acentos corretos no terminal.
Console.OutputEncoding = System.Text.Encoding.UTF8;

// Cultura brasileira: formata dinheiro como "R$ 12.000,00".
var ptBR = new CultureInfo("pt-BR");

// Três objetos diferentes da classe Veiculo.
var uno = new Veiculo("Fiat Uno", "ABC-1234", 1998, 12000m);
var civic = new Veiculo("Honda Civic", "BRA2E19", 2020, 95000m);
var corolla = new Veiculo("Toyota Corolla", "QWE1R23", 2023, 140000m);

var veiculos = new List<Veiculo> { uno, civic, corolla };

Console.WriteLine("=== Veículos cadastrados ===");
foreach (var v in veiculos)
{
    string situacao = v.IsentoIpva ? " (isento)" : "";
    Console.WriteLine(
        $"{v.Modelo} | {v.Placa} | {v.Ano} | {v.ValorVenal.ToString("C", ptBR)} | " +
        $"IPVA: {v.CalcularIpva().ToString("C", ptBR)}{situacao}");
}

// Testando uma validação: deve dar erro de propósito.
try
{
    var invalido = new Veiculo("Fusca", "12345", 1970, 8000m);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"\nErro esperado capturado: {ex.Message}");
}