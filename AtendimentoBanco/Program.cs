
using AtendimentoBanco;

Banco banco = new Banco();

int opcao;

do
{
    Console.WriteLine("[1] Adicionar cliente");
    Console.WriteLine("[2] Atender próximo cliente");
    Console.WriteLine("[3] Mostrar filas");
    Console.WriteLine("[4] Sair");
    Console.Write("Escolha uma opção: ");

    opcao = int.Parse(Console.ReadLine());
    Console.WriteLine();

    switch(opcao)
    {
        case 1: 
            Cliente novo = banco.CriarCliente();
            banco.AdicionarCliente(novo);
        break;

        case 2:
            banco.AtenderCliente();
        break;

        case 3:
            banco.MostrarFilas();
        break;

        default:
            Console.WriteLine("Opção Invalida");
        break;
    }  
}while (opcao != 0);