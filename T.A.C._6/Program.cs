using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T.A.C._6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Empresa emp = new Empresa();
            Funcionario clt = new Funcionario();

            emp.Funcionario = clt;
            emp.NomeEmpresa = " CI&T ";

            clt.Nome = " Amanda ";
            clt.Cargo = " Secretaria ";


            emp.ExibirInfo();
        }
        public class Empresa
        {
            public Funcionario Funcionario;
            public string NomeEmpresa;

            public void ExibirInfo()
            {
                Console.WriteLine($"Empresa: {NomeEmpresa} - Funcionario(a): {Funcionario.Nome} - Cargo: {Funcionario.Cargo} ");
            }
        }
        public class Funcionario
        {
            public string Nome;
            public string Cargo;

        }
    }
}
