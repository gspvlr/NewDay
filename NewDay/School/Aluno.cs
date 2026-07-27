using System;

namespace SistemaEscola
{
    internal class Aluno : Pessoa
    {
        public string Matricula { get; set; }
        public string Turma { get; set; }

        private double _nota;

        public double Nota
        {
            get => _nota;

            set
            {
                if (value < 0 || value > 10)
                {
                    throw new ArgumentException(
                        "A nota deve estar entre 0 e 10."
                    );
                }

                _nota = value;
            }
        }

        public Aluno(
            string nome,
            int idade,
            string cpf,
            string matricula,
            string turma,
            double nota
        ) : base(nome, idade, cpf)
        {
            Matricula = matricula;
            Turma = turma;
            Nota = nota;
        }

        public string VerificarSituacao()
        {
            if (Nota >= 7)
            {
                return "Aprovado";
            }

            return "Reprovado";
        }

        public override void ExibirInformacoes()
        {
            Console.WriteLine("\n--- DADOS DO ALUNO ---");

            base.ExibirInformacoes();

            Console.WriteLine($"Matrícula: {Matricula}");
            Console.WriteLine($"Turma: {Turma}");
            Console.WriteLine($"Nota: {Nota:F1}");
            Console.WriteLine($"Situação: {VerificarSituacao()}");
        }
    }
}