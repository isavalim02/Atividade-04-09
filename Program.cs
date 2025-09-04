using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace teste
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Produto produto = new Produto();
            int opcao = 0;

            while (opcao != 6) 
            {
                Console.WriteLine("Escolha a opção desejada:");
                Console.WriteLine("1- Cadastrar produto");
                Console.WriteLine("2- Exibir produto");
                Console.WriteLine("3- Atualizar preço");
                Console.WriteLine("4- Atualizar quantidade");
                Console.WriteLine("5- Mostrar valor total em estoque");
                Console.WriteLine("6- Sair");
                Console.Write("-> ");
                opcao = int.Parse(Console.ReadLine());
                Console.Clear();

                switch (opcao)
                {
                    case 1:
                        Console.Write("Nome do produto: ");
                        produto.nome = Console.ReadLine();

                        Console.Write("Preço do produto: ");
                        produto.preco = double.Parse(Console.ReadLine());

                        Console.Write("Quantidade de itens: ");
                        produto.quantidade = int.Parse(Console.ReadLine());

                        Console.Write("Categoria do produto: ");
                        produto.categoria = Console.ReadLine();

                        Console.WriteLine("Produto cadastrado com sucesso!");
                        Console.Clear();
                        break;
                        

                    case 2:
                        produto.Exibir();
                        break;


                    case 3:
                        Console.Write("Digite o preço novo: ");
                        produto.preco = double.Parse(Console.ReadLine());
                        Console.WriteLine("Preço atualizado!");
                        Console.Clear();
                        break;

                    case 4:
                        Console.Write("Digite a nova quantidade: ");
                        produto.quantidade = int.Parse(Console.ReadLine());
                        Console.WriteLine("Quantidade atualizada!");

                        break;

                    case 5:
                        double valorTotal = produto.preco * produto.quantidade;
                        Console.WriteLine($"Valor total em estoque: R$ {valorTotal}");
                        break;

                    case 6:
                        Console.WriteLine("Saindo...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }
        }
        public class Produto
        {
            public string nome;
            public double preco;
            public int quantidade;
            public string categoria;

            public void Exibir()
            {
                Console.WriteLine("=== Dados do Produto ===");
                Console.WriteLine($"Nome: {nome}");
                Console.WriteLine($"Preço: R$ {preco}");
                Console.WriteLine($"Quantidade: {quantidade}");
                Console.WriteLine($"Categoria: {categoria}");
                Console.WriteLine();
            }
        }
    }

}
     

