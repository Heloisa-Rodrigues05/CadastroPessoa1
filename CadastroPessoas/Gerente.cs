using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroPessoas
{
    public class Gerente : Funcionario
    {
        public string Departameto;

        public Gerente(
        string nome,
          int idade,
         decimal salario,
        string departamento )
            : base(nome, idade, salario)
        {
            departamento = departamento;
        }

        public void ExibirDadosGerente()
        {
            Console.WriteLine("Departamento: " + Departameto);
            ExibirDadosFuncionario();
        }
    }
}
