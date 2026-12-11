using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroPessoas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cliente cliente = new Cliente();
            cliente.SetNome("Ana Souza");
            cliente.SetIdade(28);
            cliente.CodigoCliente = "CLI-001";
            Console.WriteLine(cliente.CodigoCliente);

            Funcionario funcionario = new Funcionario();
               cliente.SetNome("Carlos Lima");
              cliente.SetIdade(35);

            Gerente gerente = new Gerente();
               cliente.SetNome("Marina Alves");
              cliente.SetIdade(42);

            Console.WriteLine("=== CLIENTE ===");
            cliente.ExibirDadosCliente();

            Console.WriteLine();
            Console.WriteLine("=== FUNCIONÁRIO ===");
            funcionario.ExibirDadosFuncionario();

            Console.WriteLine();
            Console.WriteLine("=== GERENTE ===");
            gerente.ExibirDadosGerente();

            Console.ReadKey();
        }
    }
}
