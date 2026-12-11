using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroPessoas
{
    public class Gerente : Funcionario
    {
        private string departamento;

        public Gerente()
           : base()
        {
            departamento = null;
        }
        public Gerente(
        string nome,
          int idade,
         decimal salario,
        string departamento )
            : base(nome, idade, salario)
        {
           this.departamento = departamento;
        }

        public void ExibirDadosGerente()
        {
            Console.WriteLine("Departamento: " + departamento);
            ExibirDadosFuncionario();
        }

        public override void Apresentar()
        {
            Console.WriteLine("Gerente: " + GetNome());
            Console.WriteLine("Idade: " + Idade);
            Console.WriteLine("Salário: " + Salario);
            Console.WriteLine("Departamento: " + departamento);
        }
    }
}
