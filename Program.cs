using CRUDC_;

Produto produto = new Produto();
int opcao;

do
{
    Console.WriteLine("\nMenu de Opções:");
    Console.WriteLine("1 - Adicionar Produto");
    Console.WriteLine("2 - Listar Produtos");
    Console.WriteLine("3 - Atualizar Produto");
    Console.WriteLine("4 - Remover Produto");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha uma opção: ");
    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Console.Write("Digite o nome do produto: ");
            string nomeProduto = Console.ReadLine();
            produto.AdicionarProduto(nomeProduto);
            break;
        case 2:
            produto.ListarProdutos();
            break;
        case 3:
            Console.Write("Digite o índice do produto a ser atualizado: ");
            int indiceAtualizar = int.Parse(Console.ReadLine());
            Console.Write("Digite o novo nome do produto: ");
            string novoNomeProduto = Console.ReadLine();
            produto.AtualizarProduto(indiceAtualizar, novoNomeProduto);
            break;
        case 4:
            Console.Write("Digite o índice do produto a ser removido: ");
            int indiceRemover = int.Parse(Console.ReadLine());
            produto.RemoverProduto(indiceRemover);
            break;
        case 0:
            Console.WriteLine("Saindo do programa...");
            break;
        default:
            Console.WriteLine("Opção inválida. Tente novamente.");
            break;
    }
} while (opcao != 0);

