using System.Globalization;
using GerenciadorFrota.Models;
using GerenciadorFrota.Services;

namespace GerenciadorFrota.UI;

public class Menu
{
    private readonly Frota _frota;
    private readonly CultureInfo _ptBR = new("pt-BR");

    // O Menu RECEBE a frota pronta pelo construtor.
    public Menu(Frota frota)
    {
        _frota = frota;
    }

    // ================= LOOP PRINCIPAL =================

        public void Executar()
    {
        bool continuar = true;

        while (continuar)
        {
            ExibirMenuPrincipal();
            string? opcao = Console.ReadLine();

            try
            {
                switch (opcao?.Trim())
                {
                    case "1": Cadastrar(); break;
                    case "2": Listar(); break;
                    case "3": Buscar(); break;
                    case "4": Detalhes(); break;
                    case "5": Remover(); break;
                    case "6": Relatorio(); break;
                    case "0": continuar = false; break;
                    default:
                        MostrarErro("Opção inválida. Digite um número de 0 a 6.");
                        Pausar();
                        break;
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MostrarErro($"Erro ao salvar os dados em arquivo: {ex.Message}");
                Pausar();
            }
        }

        Console.Clear();
        MostrarInfo("Até logo!");
    }
    private void ExibirMenuPrincipal()
    {
        Console.Clear();
        MostrarTitulo("GERENCIADOR DE FROTA");
        Console.WriteLine(" 1. Cadastrar veículo");
        Console.WriteLine(" 2. Listar veículos");
        Console.WriteLine(" 3. Buscar veículo");
        Console.WriteLine(" 4. Detalhes do veículo");
        Console.WriteLine(" 5. Remover veículo");
        Console.WriteLine(" 6. Relatório da frota");
        Console.WriteLine(" 0. Sair");
        Console.WriteLine(new string('=', 40));
        Console.Write("Escolha uma opção: ");
    }

    // ================= OPÇÕES DO MENU =================

    private void Cadastrar()
    {
        MostrarTitulo("CADASTRAR VEÍCULO");

        string modelo = LerTexto("Modelo: ");
        string placa = LerPlaca("Placa (ABC-1234 ou ABC1D23): ");
        int ano = LerInteiro("Ano: ");
        decimal valor = LerDecimal("Valor venal (ex: 45000,50): ");

        try
        {
            var veiculo = new Veiculo(modelo, placa, ano, valor);
            _frota.Cadastrar(veiculo);
            MostrarSucesso($"Veículo {veiculo.Modelo} ({veiculo.Placa}) cadastrado com sucesso!");
        }
        catch (ArgumentException ex)
        {
            MostrarErro(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            MostrarErro(ex.Message);
        }

        Pausar();
    }

    private void Listar()
    {
        MostrarTitulo("VEÍCULOS CADASTRADOS");

        if (_frota.Quantidade == 0)
            MostrarAviso("Nenhum veículo cadastrado.");
        else
            ExibirTabela(_frota.Veiculos);

        Pausar();
    }

    private void Buscar()
    {
        MostrarTitulo("BUSCAR VEÍCULO");

        string termo = LerTexto("Digite parte do modelo ou da placa: ");
        var resultados = _frota.Buscar(termo);

        if (resultados.Count == 0)
            MostrarAviso($"Nenhum veículo encontrado para \"{termo}\".");
        else
            ExibirTabela(resultados);

        Pausar();
    }

    private void Detalhes()
    {
        MostrarTitulo("DETALHES DO VEÍCULO");

        string placa = LerPlaca("Placa do veículo: ");
        var veiculo = _frota.BuscarPorPlaca(placa);

        if (veiculo == null)
        {
            MostrarAviso("Veículo não encontrado.");
        }
        else
        {
            Console.WriteLine(new string('-', 40));
            Console.WriteLine($"Modelo:        {veiculo.Modelo}");
            Console.WriteLine($"Placa:         {veiculo.Placa}");
            Console.WriteLine($"Ano:           {veiculo.Ano} ({veiculo.Idade} anos)");
            Console.WriteLine($"Valor venal:   {Dinheiro(veiculo.ValorVenal)}");
            Console.WriteLine($"Alíquota IPVA: {Veiculo.AliquotaIpva.ToString("P1", _ptBR)}");
            Console.WriteLine($"IPVA:          {Dinheiro(veiculo.CalcularIpva())}");
            Console.WriteLine($"Situação:      {(veiculo.IsentoIpva ? "Isento de IPVA" : "IPVA a pagar")}");
            Console.WriteLine(new string('-', 40));
        }

        Pausar();
    }

    private void Remover()
    {
        MostrarTitulo("REMOVER VEÍCULO");

        string placa = LerPlaca("Placa do veículo: ");
        var veiculo = _frota.BuscarPorPlaca(placa);

        if (veiculo == null)
        {
            MostrarAviso("Veículo não encontrado.");
        }
        else if (Confirmar($"Remover {veiculo.Modelo} ({veiculo.Placa})?"))
        {
            _frota.Remover(veiculo.Placa);
            MostrarSucesso("Veículo removido com sucesso!");
        }
        else
        {
            MostrarAviso("Remoção cancelada.");
        }

        Pausar();
    }

    private void Relatorio()
    {
        MostrarTitulo("RELATÓRIO DA FROTA");

        if (_frota.Quantidade == 0)
        {
            MostrarAviso("Nenhum veículo cadastrado.");
        }
        else
        {
            var maisAntigo = _frota.VeiculoMaisAntigo;

            Console.WriteLine($"Total de veículos:    {_frota.Quantidade}");
            Console.WriteLine($"Valor total da frota: {Dinheiro(_frota.ValorTotalFrota)}");
            Console.WriteLine($"IPVA total:           {Dinheiro(_frota.IpvaTotal)}");
            Console.WriteLine($"Isentos de IPVA:      {_frota.QuantidadeIsentos}");

            if (maisAntigo != null)
                Console.WriteLine($"Mais antigo:          {maisAntigo.Modelo} ({maisAntigo.Ano})");
        }

        Pausar();
    }

    // ================= EXIBIÇÃO =================

    private void ExibirTabela(IEnumerable<Veiculo> veiculos)
    {
        Console.WriteLine($"{"Modelo",-22}{"Placa",-10}{"Ano",-6}{"Valor venal",15}{"IPVA",15}");
        Console.WriteLine(new string('-', 68));

        foreach (var v in veiculos)
        {
            Console.WriteLine(
                $"{v.Modelo,-22}{v.Placa,-10}{v.Ano,-6}{Dinheiro(v.ValorVenal),15}{Dinheiro(v.CalcularIpva()),15}");
        }
    }

    private string Dinheiro(decimal valor) => valor.ToString("C", _ptBR);

    private void MostrarTitulo(string titulo)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(new string('=', 40));
        Console.WriteLine($"  {titulo}");
        Console.WriteLine(new string('=', 40));
        Console.ResetColor();
    }

    private void MostrarSucesso(string mensagem) => MostrarColorido(mensagem, ConsoleColor.Green);
    private void MostrarErro(string mensagem) => MostrarColorido(mensagem, ConsoleColor.Red);
    private void MostrarAviso(string mensagem) => MostrarColorido(mensagem, ConsoleColor.Yellow);
    private void MostrarInfo(string mensagem) => MostrarColorido(mensagem, ConsoleColor.Cyan);

    private void MostrarColorido(string mensagem, ConsoleColor cor)
    {
        Console.ForegroundColor = cor;
        Console.WriteLine(mensagem);
        Console.ResetColor();
    }

    private void Pausar()
    {
        Console.WriteLine("\nPressione ENTER para voltar ao menu...");
        Console.ReadLine();
    }

    // ================= LEITURA DO TECLADO (com validação) =================

    private string LerTexto(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string? entrada = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(entrada))
                return entrada.Trim();

            MostrarErro("Este campo não pode ficar vazio.");
        }
    }

    private int LerInteiro(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string? entrada = Console.ReadLine();

            if (int.TryParse(entrada, out int valor))
                return valor;

            MostrarErro("Digite um número inteiro válido.");
        }
    }

    private decimal LerDecimal(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string? entrada = Console.ReadLine()?.Trim();

            // Sem separador de milhar: use vírgula para os centavos (ex: 45000,50).
            if (decimal.TryParse(entrada, NumberStyles.AllowDecimalPoint, _ptBR, out decimal valor))
                return valor;

            MostrarErro("Valor inválido. Use vírgula para centavos e sem pontos. Ex: 45000,50");
        }
    }

    private string LerPlaca(string mensagem)
    {
        while (true)
        {
            string entrada = LerTexto(mensagem);

            try
            {
                return Veiculo.NormalizarPlaca(entrada);
            }
            catch (ArgumentException ex)
            {
                MostrarErro(ex.Message);
            }
        }
    }

    private bool Confirmar(string pergunta)
    {
        while (true)
        {
            Console.Write($"{pergunta} (S/N): ");
            string? resposta = Console.ReadLine()?.Trim().ToUpper();

            if (resposta == "S") return true;
            if (resposta == "N") return false;

            MostrarErro("Responda com S ou N.");
        }
    }
}