using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T.A.C._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Disciplina materia = new Disciplina();
            Professor prof = new Professor();

            materia.Professor = prof;
            materia.NomeDisciplina = " Desenvolvimento de Sistemas ";

            prof.Nome = " André ";
            prof.Especialidade = " Banco de dados ";


            materia.ExibirProf();
        }
        public class Disciplina
        {
            public Professor Professor;
            public string NomeDisciplina;

            public void ExibirProf()
            {
                Console.WriteLine($"Disciplina: {NomeDisciplina} - Professor(a): {Professor.Nome} - Especialidade: {Professor.Especialidade} ");
            }
        }
        public class Professor
        {
            public string Nome;
            public string Especialidade;

        }
    }
}
