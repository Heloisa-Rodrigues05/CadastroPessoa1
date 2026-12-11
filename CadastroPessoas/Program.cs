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

            Cliente clienteSemCodigo = new Cliente("Bruno Lima", 31);

            Cliente clienteComCodigo = new Cliente(
                "Ana Souza",
                28,
                "CLI-001");


            Cliente cliente = new Cliente();
            cliente.SetNome("Ana Souza");
            cliente.Idade = 28;
            cliente.CodigoCliente = "CLI-001";
            Console.WriteLine(cliente.Idade);


            Funcionario funcionario = new Funcionario();
               cliente.SetNome("Carlos Lima");
              cliente.Idade = 35;


            Gerente gerente = new Gerente();
               cliente.SetNome("Marina Alves");
              cliente.Idade = 42;


            Pessoa pessoaCliente = cliente;
            Pessoa pessoaFuncionario = funcionario;
            Pessoa pessoaGerente = gerente;

            pessoaCliente.Apresentar();
            pessoaFuncionario.Apresentar();
            pessoaGerente.Apresentar();


            Console.WriteLine("=== CLIENTE ===");
            cliente.ExibirDadosCliente();


            Console.WriteLine();
            Console.WriteLine("=== FUNCIONÁRIO ===");
            funcionario.ExibirDadosFuncionario();


            Console.WriteLine();
            Console.WriteLine("=== GERENTE ===");
            gerente.ExibirDadosGerente();


            cliente.Apresentar();
            cliente.Apresentar(true);


            Console.ReadKey();

        }
    }
}
