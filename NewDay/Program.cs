using System;

namespace SistemaEscola
{
    internal class Program
    {
        private static void Main()
        {
            try
            {
                Aluno aluno = new Aluno(
                    "Gabriel",
                    20,
                    "111.111.111-11",
                    "A001",
                    "Turma de C#",
                    8.5
                );

                Professor professor = new Professor(
                    "Carlos",
                    35,
                    "222.222.222-22",
                    4500,
                    "Programação"
                );

                Diretor diretor = new Diretor(
                    "Marcos",
                    45,
                    "333.333.333-33",
                    7500,
                    "Integral",
                    15
                );

                
                Pessoa[] pessoas = { aluno, professor, diretor };

                foreach (Pessoa pessoa in pessoas)
                {
                    pessoa.ExibirInformacoes();
                }

                professor.DarAula();
                diretor.RealizarReuniao();
            }
            catch (ArgumentException erro)
            {
                Console.WriteLine($"Erro: {erro.Message}");
            }

            Console.WriteLine(
                "\nPressione qualquer tecla para finalizar."
            );

            Console.ReadKey();
        }
    }
}
