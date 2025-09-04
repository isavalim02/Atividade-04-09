using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace teste
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Carro carro = new Carro ();
            carro.qtd_rodas = 4;
            carro.ptc_motor = 2.0;
            carro.qtd_porta = 4;
            carro.volante = true;
            carro.qtd_vidro = 4;
            carro.ano = 2025;
            carro.comb = "etanol";
            carro.preco = 90000;
            carro.cor = "branco";
            carro.modelo = "HB20";
            carro.marca = "Hyundai";
            carro.ExibirDados();

        }
        public class Veiculo
        {
            public int qtd_rodas;
            public double ptc_motor;

        }
        public class Carro: Veiculo
        {
            public int qtd_porta;
            public bool volante;
            public int qtd_vidro;
            public int ano;
            public string comb;
            public double preco;
            public string cor;
            public string modelo;
            public string marca;

            public void ExibirDados()
            {
                Console.WriteLine("Dados do carro");
                Console.WriteLine($"Quantidade de rodas: {qtd_rodas} ");
                Console.WriteLine($"Motor: {ptc_motor}");
                Console.WriteLine($"Quantidade de portass: {qtd_porta}");
                Console.WriteLine($"Volante: {volante}");
                Console.WriteLine($"Quantidade de vidros: {qtd_vidro}");
                Console.WriteLine($"Fabricação em: {ano}");
                Console.WriteLine($"Tipo de combustivel: {comb}");
                Console.WriteLine($"Preço: {preco}");
                Console.WriteLine($"Cor: {cor}");
                Console.WriteLine($"Modelo: {modelo}");
                Console.WriteLine($"Marca: {marca}");
            }
        }
    }
}
