using GerenciadorFrota.Models;
using GerenciadorFrota.Services;
using GerenciadorFrota.UI;
using GerenciadorFrota.Utils;

// Garante acentos corretos no terminal.
Console.OutputEncoding = System.Text.Encoding.UTF8;

// O arquivo fica em Data/frota.json, dentro da pasta do projeto.
string caminho = Path.Combine(Directory.GetCurrentDirectory(), "Data", "frota.json");

var persistencia = new Persistencia(caminho);
bool primeiraExecucao = !persistencia.ArquivoExiste;

// A Frota carrega os dados salvos ao ser criada.
var frota = new Frota(persistencia);

// Se o arquivo estava ilegível, avisa antes de abrir o menu.
if (persistencia.Aviso != null)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine(persistencia.Aviso);
    Console.ResetColor();
    Console.WriteLine("\nPressione ENTER para continuar...");
    Console.ReadLine();
}

// Só na primeira execução: cadastra 3 veículos de exemplo (3 objetos da classe Veiculo).
if (primeiraExecucao)
{
    frota.Cadastrar(new Veiculo("Fiat Uno", "ABC-1234", 1998, 12000m));
    frota.Cadastrar(new Veiculo("Honda Civic", "BRA2E19", 2020, 95000m));
    frota.Cadastrar(new Veiculo("Toyota Corolla", "QWE1R23", 2023, 140000m));
}

var menu = new Menu(frota);
menu.Executar();