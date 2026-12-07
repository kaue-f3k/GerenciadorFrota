# Gerenciador de Frota de Veículos

Sistema de gerenciamento de frota desenvolvido em **C# (aplicação Console)** como Mini-Projeto de **Programação Orientada a Objetos (POO)**, com versionamento em **Git** e publicação no **GitHub**.

## Descrição

O programa permite cadastrar, listar, buscar e remover veículos de uma frota, consultar os detalhes de cada um (incluindo o cálculo do IPVA) e gerar um relatório geral. Os dados são salvos automaticamente em um arquivo JSON e carregados novamente na próxima vez que o programa for aberto.

## Objetivo

Demonstrar, em um sistema pequeno e funcional, os fundamentos da Programação Orientada a Objetos: classes, objetos, encapsulamento, construtores, validação de dados, coleções de objetos e separação de responsabilidades.

## Funcionalidades

- **Cadastrar veículo:** informa modelo, placa, ano e valor venal, com validação dos dados.
- **Listar veículos:** exibe a frota em formato de tabela, com valor venal e IPVA de cada veículo.
- **Buscar veículo:** busca parcial por modelo ou por placa, sem diferenciar maiúsculas de minúsculas.
- **Detalhes do veículo:** mostra todas as informações, a idade, a alíquota e o IPVA.
- **Remover veículo:** remove pela placa, com confirmação.
- **Relatório da frota:** total de veículos, valor total, IPVA total, quantidade de isentos e veículo mais antigo.
- **Persistência em JSON:** salva automaticamente a cada cadastro ou remoção.
- **Validações:** modelo vazio, placa em formato inválido, ano fora do intervalo, valor menor ou igual a zero, placa duplicada e entradas não numéricas.

## Tecnologias utilizadas

- **C#** com **.NET SDK 8.0** ou superior
- **System.Text.Json** (já incluído no .NET) para a persistência
- **LINQ** para somas, contagens e buscas
- **Expressões regulares** para validar a placa
- **Git** e **GitHub** para versionamento e publicação

## Conceitos de POO aplicados

| Conceito | Onde aparece | Por que foi usado |
|---|---|---|
| Classe e objeto | `Veiculo` e suas instâncias | Representar cada veículo da frota |
| Atributos e propriedades | `Modelo`, `Placa`, `Ano`, `ValorVenal` | Guardar os dados do veículo |
| Encapsulamento | `private set` nas propriedades e lista privada em `Frota` | Impedir alterações fora das regras da classe |
| Construtor com validação | `Veiculo(...)` | Garantir que não exista veículo inválido |
| Método de comportamento | `CalcularIpva()` | O objeto sabe calcular o próprio imposto |
| Propriedades calculadas | `Idade`, `IsentoIpva`, `ValorTotalFrota` | Valores derivados, sempre atualizados |
| Método estático | `Veiculo.NormalizarPlaca()` | Regra que não depende de um veículo específico |
| Constantes | `AliquotaIpva`, `IdadeIsencaoIpva` | Evitar "números mágicos" no código |
| Lista de objetos | `List<Veiculo>` em `Frota` | Gerenciar vários veículos em conjunto |
| Separação de responsabilidades | `Models`, `Services`, `UI`, `Utils` | Cada classe cuida de uma única tarefa |
| Composição e injeção de dependência | `Menu` recebe `Frota`; `Frota` recebe `Persistencia` | Reduzir o acoplamento entre as classes |
| Tratamento de exceções | `try/catch` no `Menu` e na `Persistencia` | Mostrar erros ao usuário sem travar o programa |

## Estrutura do projeto

```
GerenciadorFrota/
├── Program.cs                  # Ponto de entrada: monta as peças e inicia o menu
├── GerenciadorFrota.csproj     # Configuração do projeto .NET
├── Models/
│   └── Veiculo.cs              # Classe do veículo: dados, validação e CalcularIpva()
├── Services/
│   └── Frota.cs                # Gerencia a lista de veículos: cadastro, busca, remoção e relatório
├── UI/
│   └── Menu.cs                 # Menu interativo, leitura do teclado, cores e mensagens
├── Utils/
│   └── Persistencia.cs         # Salva e carrega a frota em JSON
├── Data/
│   └── frota.json              # Gerado automaticamente ao usar o programa (não versionado)
├── README.md
└── .gitignore
```

**Como as classes se comunicam:**

```
Program → Menu → Frota → Veiculo
                   ↓
             Persistencia (JSON)
```

- `Menu` conversa com o usuário e chama a `Frota`.
- `Frota` guarda a lista de veículos e usa a `Persistencia` para salvar.
- `Veiculo` não conhece menu nem arquivo: só cuida de si mesmo.

## Como executar

**Pré-requisitos:** [.NET SDK 8.0](https://dotnet.microsoft.com/download) ou superior e [Git](https://git-scm.com/).

```bash
git clone https://github.com/SEU-USUARIO/GerenciadorFrota.git
cd GerenciadorFrota
dotnet run
```

Execute o `dotnet run` **de dentro da pasta do projeto**, pois é ali que o programa cria a pasta `Data` com o arquivo de dados.

Na primeira execução, o sistema cadastra três veículos de exemplo. Nas execuções seguintes, ele usa os dados salvos.

## Como usar

O programa abre um menu numerado. Digite o número da opção e pressione `ENTER`:

```
 1. Cadastrar veículo
 2. Listar veículos
 3. Buscar veículo
 4. Detalhes do veículo
 5. Remover veículo
 6. Relatório da frota
 0. Sair
```

**Formatos aceitos:**

- **Placa:** modelo antigo (`ABC-1234` ou `ABC1234`) ou Mercosul (`ABC1D23`). O hífen é opcional e as letras podem ser minúsculas.
- **Ano:** entre 1900 e o ano seguinte ao atual.
- **Valor venal:** use vírgula para os centavos e **não** use ponto de milhar. Exemplo: `45000,50`.

Os veículos de exemplo da primeira execução são o Fiat Uno (`ABC1234`), o Honda Civic (`BRA2E19`) e o Toyota Corolla (`QWE1R23`).

## Exemplos de utilização

**Listar veículos (opção 2):**

```
Modelo                Placa     Ano       Valor venal           IPVA
--------------------------------------------------------------------
Fiat Uno              ABC1234   1998     R$ 12.000,00        R$ 0,00
Honda Civic           BRA2E19   2020     R$ 95.000,00    R$ 3.800,00
Toyota Corolla        QWE1R23   2023    R$ 140.000,00    R$ 5.600,00
```

**Detalhes de um veículo (opção 4, placa `BRA2E19`):**

```
Modelo:        Honda Civic
Placa:         BRA2E19
Ano:           2020 (6 anos)
Valor venal:   R$ 95.000,00
Alíquota IPVA: 4,0%
IPVA:          R$ 3.800,00
Situação:      IPVA a pagar
```

**Relatório da frota (opção 6, com os três veículos de exemplo):**

```
Total de veículos:    3
Valor total da frota: R$ 247.000,00
IPVA total:           R$ 9.400,00
Isentos de IPVA:      1
Mais antigo:          Fiat Uno (1998)
```

## Regra do IPVA (didática)

O método `CalcularIpva()` usa regras **simplificadas, apenas para fins didáticos**:

- Alíquota de **4%** sobre o valor venal.
- Veículos com **20 anos ou mais** são **isentos**.

Na prática, a alíquota e as regras de isenção variam conforme o estado e o tipo de veículo. Para adaptar, basta alterar as constantes `AliquotaIpva` e `IdadeIsencaoIpva` em `Models/Veiculo.cs`.

## Persistência dos dados

- Os veículos são gravados em `Data/frota.json` a cada cadastro ou remoção.
- Ao iniciar, o programa carrega esse arquivo, e os dados não se perdem ao fechar.
- Se o arquivo estiver ilegível, o sistema avisa, guarda uma cópia como `frota.json.corrompido` e inicia com a frota vazia.
- A pasta `Data/` está no `.gitignore`, pois contém dados gerados pelo uso e não código.

## Git e GitHub

O projeto foi desenvolvido em etapas, com commits sucessivos:

1. `feat: estrutura inicial do projeto e classe Veiculo`
2. `feat: adiciona classe Frota com cadastro, busca, remoção e relatório`
3. `feat: adiciona menu interativo com validação de entrada`
4. `feat: adiciona persistência dos veículos em arquivo JSON`
5. `docs: adiciona README do projeto`

Comandos utilizados: `git init`, `git status`, `git add`, `git commit`, `git log`, `git branch`, `git remote` e `git push`.

Repositório: https://github.com/SEU-USUARIO/GerenciadorFrota

## Possíveis melhorias futuras

- Editar os dados de um veículo já cadastrado.
- Diferentes alíquotas de IPVA por tipo de veículo e por estado.
- Testes automatizados para as classes `Veiculo` e `Frota`.

## Autor

**Kauê Ferreira Rodrigues**, 2º anno B-Sistemas.
    