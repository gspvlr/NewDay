using System;

namespace SistemaEscola
{
    internal abstract class Funcionario : Pessoa
    {
        private double _salario;

        public double Salario
        {
            get => _salario;

            set
            {
                if (value < 0)
                {
                    throw new ArgumentException(
                        "O salário não pode ser negativo."
                    );
                }

                _salario = value;
            }
        }

        public Funcionario(
            string nome,
            int idade,
            string cpf,
            double salario
        ) : base(nome, idade, cpf)
        {
            Salario = salario;
        }

        public override void ExibirInformacoes()
        {
            base.ExibirInformacoes();

            Console.WriteLine($"Salário: R$ {Salario:F2}");
        }
    }
}
