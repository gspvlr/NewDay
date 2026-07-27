using System;

namespace SistemaEscola
{
    
    internal abstract class Pessoa
    {
        public string Nome { get; set; }

        private int _idade;

        public int Idade
        {
            get => _idade;

            set
            {
                if (value < 0)
                {
                    throw new ArgumentException(
                        "A idade não pode ser negativa."
                    );
                }

                _idade = value;
            }
        }

        public string Cpf { get; set; }

        public Pessoa(string nome, int idade, string cpf)
        {
            Nome = nome;
            Idade = idade;
            Cpf = cpf;
        }

        public virtual void ExibirInformacoes()
        {
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Idade: {Idade}");
            Console.WriteLine($"CPF: {Cpf}");
        }
    }
}
