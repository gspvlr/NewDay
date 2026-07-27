using System;

namespace SistemaEscola
{
    internal class Diretor : Funcionario
    {
        public string Turno { get; set; }

        private int _anosExperiencia;

        public int AnosExperiencia
        {
            get => _anosExperiencia;

            set
            {
                if (value < 0)
                {
                    throw new ArgumentException(
                        "Os anos de experiência não podem ser negativos."
                    );
                }

                _anosExperiencia = value;
            }
        }

        public Diretor(
            string nome,
            int idade,
            string cpf,
            double salario,
            string turno,
            int anosExperiencia
        ) : base(nome, idade, cpf, salario)
        {
            Turno = turno;
            AnosExperiencia = anosExperiencia;
        }

        public void RealizarReuniao()
        {
            Console.WriteLine(
                $"\nO diretor {Nome} está realizando uma reunião."
            );
        }

        public override void ExibirInformacoes()
        {
            Console.WriteLine("\n--- DADOS DO DIRETOR ---");

            base.ExibirInformacoes();

            Console.WriteLine($"Turno: {Turno}");
            Console.WriteLine(
                $"Anos de experiência: {AnosExperiencia}"
            );
        }
    }
}
