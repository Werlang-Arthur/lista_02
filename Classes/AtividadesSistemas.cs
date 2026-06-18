public class AtividadesSistemas
{
    public static void Atividade19()
    {
        Console.Write("Informe o saldo inicial: ");
double saldo = double.Parse(Console.ReadLine()!);

int opcao;

do
{
    Console.Write("Escolha a operação: ");
    opcao = int.Parse(Console.ReadLine()!);

    if (opcao == 1)
    {
        Console.Write("Informe o valor da movimentação: ");
        double valor = double.Parse(Console.ReadLine()!);

        saldo += valor;

        Console.WriteLine($"Entrada registrada. Saldo atual: R$ {saldo:F2}");
    }
    else if (opcao == 2)
    {
        Console.Write("Informe o valor da movimentação: ");
        double valor = double.Parse(Console.ReadLine()!);

        if (valor <= saldo)
        {
            saldo -= valor;
            Console.WriteLine($"Saída registrada. Saldo atual: R$ {saldo:F2}");
        }
        else
        {
            Console.WriteLine("Saldo insuficiente.");
        }
    }

} while (opcao != 3);

Console.WriteLine($"Saldo final: R$ {saldo:F2}");
    }
    public static void Atividade20()
    {
        Console.Write("Informe a quantidade inicial em estoque: ");
int estoque = int.Parse(Console.ReadLine()!);

int opcao;

do
{
    Console.Write("Escolha a operação: ");
    opcao = int.Parse(Console.ReadLine()!);

    if (opcao == 1)
    {
        Console.Write("Informe a quantidade movimentada: ");
        int quantidade = int.Parse(Console.ReadLine()!);

        estoque += quantidade;

        Console.WriteLine($"Entrada registrada. Estoque atual: {estoque}");
    }
    else if (opcao == 2)
    {
        Console.Write("Informe a quantidade movimentada: ");
        int quantidade = int.Parse(Console.ReadLine()!);

        if (quantidade <= estoque)
        {
            estoque -= quantidade;
            Console.WriteLine($"Saída registrada. Estoque atual: {estoque}");
        }
        else
        {
            Console.WriteLine("Quantidade insuficiente em estoque.");
        }
    }
    else if (opcao == 3)
    {
        Console.WriteLine($"Estoque atual: {estoque}");
    }

} while (opcao != 4);

Console.WriteLine($"Estoque final: {estoque}");
    }
}