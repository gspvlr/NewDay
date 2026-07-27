using System;

namespace SistemaEscola
{
    internal class Professor : Funcionario
    {
        public string Disciplina { get; set; }

        public Professor(
            string nome,
            int idade,
            string cpf,
            double salario,
            string disciplina
        ) : base(nome, idade, cpf, salario)
        {
            Disciplina = disciplina;
        }

        public void DarAula()
        {
            Console.WriteLine(
                $"\nO professor {Nome} está dando aula de {Disciplina}."
            );
        }

        public override void ExibirInformacoes()
        {
            Console.WriteLine("\n--- DADOS DO PROFESSOR ---");

            base.ExibirInformacoes();

            Console.WriteLine($"Disciplina: {Disciplina}");
        }
    }
}