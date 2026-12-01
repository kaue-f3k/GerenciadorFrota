using System.Globalization;
using GerenciadorFrota.Models;
using GerenciadorFrota.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;
var ptBR = new CultureInfo("pt-BR");

var frota = new Frota();

// Três objetos Veiculo cadastrados na frota.
frota.Cadastrar(new Veiculo("Fiat Uno", "ABC-1234", 1998, 12000m));
frota.Cadastrar(new Veiculo("Honda Civic", "BRA2E19", 2020, 95000m));
frota.Cadastrar(new Veiculo("Toyota Corolla", "QWE1R23", 2023, 140000m));

Console.WriteLine($"Veículos na frota: {frota.Quantidade}");

// Teste: placa duplicada (minúscula de propósito).
try
{
    frota.Cadastrar(new Veiculo("Outro Uno", "abc1234", 2010, 15000m));
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Erro esperado: {ex.Message}");
}

// Teste: buscas parciais.
Console.WriteLine("\n=== Busca por 'co' ===");
foreach (var v in frota.Buscar("co"))
    Console.WriteLine($"{v.Modelo} | {v.Placa}");

Console.WriteLine("\n=== Busca por 'bra' ===");
foreach (var v in frota.Buscar("bra"))
    Console.WriteLine($"{v.Modelo} | {v.Placa}");

// Teste: relatório.
Console.WriteLine("\n=== Relatório ===");
Console.WriteLine($"Total de veículos: {frota.Quantidade}");
Console.WriteLine($"Valor total da frota: {frota.ValorTotalFrota.ToString("C", ptBR)}");
Console.WriteLine($"IPVA total: {frota.IpvaTotal.ToString("C", ptBR)}");
Console.WriteLine($"Isentos de IPVA: {frota.QuantidadeIsentos}");

var maisAntigo = frota.VeiculoMaisAntigo;
if (maisAntigo != null)
    Console.WriteLine($"Mais antigo: {maisAntigo.Modelo} ({maisAntigo.Ano})");

// Teste: remoção.
bool removido = frota.Remover("ABC-1234");
Console.WriteLine($"\nRemoção do Uno: {(removido ? "sucesso" : "não encontrado")}");

bool removidoInexistente = frota.Remover("ZZZ9Z99");
Console.WriteLine($"Remoção de placa inexistente: {(removidoInexistente ? "sucesso" : "não encontrado")}");

Console.WriteLine($"Veículos na frota agora: {frota.Quantidade}");