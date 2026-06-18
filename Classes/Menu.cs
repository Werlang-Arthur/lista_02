public class Menu
{
    public static void Exibir()
    {
        int opcao;

        do
        {
            Console.Clear();

            Console.WriteLine("===== LISTA 02 =====");
    Console.WriteLine("1 - Atividade 1");
    Console.WriteLine("2 - Atividade 2");
    Console.WriteLine("3 - Atividade 3");
    Console.WriteLine("4 - Atividade 4");
    Console.WriteLine("5 - Atividade 5");
    Console.WriteLine("6 - Atividade 6");
    Console.WriteLine("7 - Atividade 7");
    Console.WriteLine("8 - Atividade 8");
    Console.WriteLine("9 - Atividade 9");
    Console.WriteLine("10 - Atividade 10");
    Console.WriteLine("11 - Atividade 11");
    Console.WriteLine("12 - Atividade 12");
    Console.WriteLine("13 - Atividade 13");
    Console.WriteLine("14 - Atividade 14");
    Console.WriteLine("15 - Atividade 15");
    Console.WriteLine("16 - Atividade 16");
    Console.WriteLine("17 - Atividade 17");
    Console.WriteLine("18 - Atividade 18");
    Console.WriteLine("19 - Atividade 19");
    Console.WriteLine("20 - Atividade 20");
    Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");

            opcao = int.Parse(Console.ReadLine()!);

            switch (opcao)
{
    case 1:
    AtividadesCondicionais.Atividade01();
    break;

case 2:
    AtividadesCondicionais.Atividade02();
    break;

case 3:
    AtividadesCondicionais.Atividade03();
    break;

case 4:
    AtividadesCondicionais.Atividade04();
    break;

case 5:
    AtividadesCondicionais.Atividade05();
    break;

case 6:
    AtividadesCondicionais.Atividade06();
    break;

case 7:
    AtividadesCondicionais.Atividade07();
    break;

case 8:
    AtividadesCondicionais.Atividade08();
    break;

case 9:
    AtividadesCondicionais.Atividade09();
    break;

case 10:
    AtividadesCondicionais.Atividade10();
    break;

case 11:
    AtividadesRepeticao.Atividade11();
    break;

case 12:
    AtividadesRepeticao.Atividade12();
    break;

case 13:
    AtividadesRepeticao.Atividade13();
    break;

case 14:
    AtividadesRepeticao.Atividade14();
    break;

case 15:
    AtividadesRepeticao.Atividade15();
    break;

case 16:
    AtividadesRepeticao.Atividade16();
    break;

case 17:
    AtividadesRepeticao.Atividade17();
    break;

case 18:
    AtividadesRepeticao.Atividade18();
    break;

case 19:
    AtividadesSistemas.Atividade19();
    break;

case 20:
    AtividadesSistemas.Atividade20();
    break;

case 0:
    Console.WriteLine("Encerrando...");
    break;

default:
    Console.WriteLine("Opção inválida!");
    break;

    
}

        Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey();
        } while (opcao != 0);
    }
}