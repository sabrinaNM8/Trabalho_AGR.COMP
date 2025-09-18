using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T.A.C._5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Paciente pct = new Paciente();
            Medico mdc = new Medico();

            pct.Medico = mdc;
            pct.Nome = " Leticia ";

            mdc.Nome = " João ";
            mdc.Especialidade = " terapeuta ";


            pct.ExibirMdc();
        }
        public class Paciente
        {
            public Medico Medico;
            public string Nome;

            public void ExibirMdc()
            {
                Console.WriteLine($"paciente: {Nome} - Medico(a): {Medico.Nome} - Especialidade: {Medico.Especialidade} ");
            }
        }
        public class Medico
        {
            public string Nome;
            public string Especialidade;

        }
    }
}
