using BancoDigital.Domain.Entities;
using BancoDigital.Domain.Entities.Contas;
using System.Linq;

List<Cliente> clientes = new();
List<Conta> contas = new();

int opcao = -1;

while (opcao != 0)
{
    Console.WriteLine("\n=== BANCO DIGITAL ===");
    Console.WriteLine("1 - Criar Cliente");
    Console.WriteLine("2 - Criar Conta");
    Console.WriteLine("3 - Depositar");
    Console.WriteLine("4 - Sacar");
    Console.WriteLine("5 - Listar Contas");
    Console.WriteLine("0 - Sair");

    Console.Write("Escolha: ");

    if (!int.TryParse(Console.ReadLine(), out opcao))
    {
        Console.WriteLine("Opção inválida!");
        continue;
    }

    switch (opcao)
    {
        case 1:
            CriarCliente(clientes);
            break;

        case 2:
            CriarConta(clientes, contas);
            break;

        case 3:
            Depositar(contas);
            break;

        case 4:
            Sacar(contas);
            break;

        case 5:
            ListarContas(contas);
            break;
    }
}

#region MÉTODOS

void CriarCliente(List<Cliente> clientes)
{
    Console.Write("Nome: ");
    var nome = Console.ReadLine();

    Console.Write("CPF: ");
    var cpf = Console.ReadLine();

    if (clientes.Any(c => c.CPF == cpf))
    {
        Console.WriteLine("CPF já cadastrado!");
        return;
    }

    Console.Write("Idade: ");
    if (!int.TryParse(Console.ReadLine(), out int idade))
    {
        Console.WriteLine("Idade inválida!");
        return;
    }

    Console.Write("Salário: ");
    if (!decimal.TryParse(Console.ReadLine(), out decimal salario))
    {
        Console.WriteLine("Salário inválido!");
        return;
    }

    Cliente cliente;

    try
    {
        if (idade >= 18)
        {
            cliente = new ClienteAdulto(nome, cpf, idade, salario);
        }
        else
        {
            Console.Write("Responsável: ");
            var responsavel = Console.ReadLine();

            cliente = new ClienteMenor(nome, cpf, idade, salario, responsavel);
        }

        clientes.Add(cliente);
        Console.WriteLine("Cliente criado com sucesso!");
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}

void CriarConta(List<Cliente> clientes, List<Conta> contas)
{
    Console.Write("CPF do cliente: ");
    var cpf = Console.ReadLine();

    var cliente = clientes.FirstOrDefault(c => c.CPF == cpf);

    if (cliente == null)
    {
        Console.WriteLine("Cliente não encontrado!");
        return;
    }

    Console.WriteLine("1 - Conta Corrente");
    Console.WriteLine("2 - Conta Poupança");

    if (!int.TryParse(Console.ReadLine(), out int tipo))
    {
        Console.WriteLine("Opção inválida!");
        return;
    }

    int numero = contas.Count + 1;

    Conta conta;

    if (tipo == 1)
        conta = new ContaCorrente(numero, cliente, 500);
    else
        conta = new ContaPoupanca(numero, cliente);

    contas.Add(conta);

    Console.WriteLine("Conta criada com sucesso!");
}

void Depositar(List<Conta> contas)
{
    Console.Write("Número da conta: ");

    if (!int.TryParse(Console.ReadLine(), out int numero))
    {
        Console.WriteLine("Número inválido!");
        return;
    }

    var conta = contas.FirstOrDefault(c => c.Numero == numero);

    if (conta == null)
    {
        Console.WriteLine("Conta não encontrada!");
        return;
    }

    Console.Write("Valor: ");

    if (!decimal.TryParse(Console.ReadLine(), out decimal valor))
    {
        Console.WriteLine("Valor inválido!");
        return;
    }

    try
    {
        conta.Depositar(valor);
        Console.WriteLine($"Depósito realizado! Saldo atual: {conta.Saldo}");
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}

void Sacar(List<Conta> contas)
{
    Console.Write("Número da conta: ");

    if (!int.TryParse(Console.ReadLine(), out int numero))
    {
        Console.WriteLine("Número inválido!");
        return;
    }

    var conta = contas.FirstOrDefault(c => c.Numero == numero);

    if (conta == null)
    {
        Console.WriteLine("Conta não encontrada!");
        return;
    }

    Console.Write("Valor: ");

    if (!decimal.TryParse(Console.ReadLine(), out decimal valor))
    {
        Console.WriteLine("Valor inválido!");
        return;
    }

    try
    {
        conta.Sacar(valor);
        Console.WriteLine($"Saque realizado! Saldo atual: {conta.Saldo}");
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}

void ListarContas(List<Conta> contas)
{
    Console.WriteLine("\n=== CONTAS ===");

    foreach (var conta in contas)
    {
        Console.WriteLine($"Conta: {conta.Numero}");
        Console.WriteLine($"Cliente: {conta.Cliente.Nome}");
        Console.WriteLine($"Tipo: {conta.GetType().Name}");
        Console.WriteLine($"Saldo: {conta.Saldo}");
        Console.WriteLine("------------------------");
    }
}

#endregion