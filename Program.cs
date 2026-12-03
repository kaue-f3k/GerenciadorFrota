using GerenciadorFrota.Models;
using GerenciadorFrota.Services;
using GerenciadorFrota.UI;

// Garante acentos corretos no terminal.
Console.OutputEncoding = System.Text.Encoding.UTF8;

var frota = new Frota();

// Veículos iniciais (3 objetos da classe Veiculo).
frota.Cadastrar(new Veiculo("Fiat Uno", "ABC-1234", 1998, 12000m));
frota.Cadastrar(new Veiculo("Honda Civic", "BRA2E19", 2020, 95000m));
frota.Cadastrar(new Veiculo("Toyota Corolla", "QWE1R23", 2023, 140000m));

// Cria o menu, entrega a frota a ele e inicia.
var menu = new Menu(frota);
menu.Executar();