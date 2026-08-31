using EscolaTecnica;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            List<Pessoa> listaPessoas = new List<Pessoa>();
            int opcao = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("--- Sistema de Cadastro ---");
                Console.WriteLine("1 - Cadastrar aluno");
                Console.WriteLine("2 - Cadastrar professor");
                Console.WriteLine("3 - Exibir todos os cadastros");
                Console.WriteLine("0 - Sair");
                Console.WriteLine("Escolha uma opção");

                string entrada = Console.ReadLine();

                if (int.TryParse(entrada, out opcao))
                {
                    switch (opcao)
                    {
                        case 1:
                            Console.Clear();
                            Console.WriteLine("--- Opção de cadastro de aluno ---");
                            Console.Write("Digite o nome do aluno: ");
                            string nomeAluno = Console.ReadLine();

                            Console.Write("Digite o curso: ");
                            string curso = Console.ReadLine();

                            listaPessoas.Add(new Aluno(nomeAluno, curso));
                            Console.WriteLine("\n Aluno cadastrado com sucesso");
                            break;

                        case 2:
                            Console.Clear();
                            Console.WriteLine("--- Opção de cadastro de professor ---");
                            Console.Write("Digite o nome do professor: ");
                            string nomeProf = Console.ReadLine();

                            Console.Write("Digite a disciplina: ");
                            string disciplina = Console.ReadLine();

                            listaPessoas.Add(new Aluno(nomeProf, disciplina));
                            Console.WriteLine("\n Professor cadastrado com sucesso");
                            break;

                        case 3:
                            Console.Clear();
                            Console.WriteLine("--- Lista de cadastros ---");
                            if (listaPessoas.Count == 0)
                            {
                                Console.WriteLine("Nenhum cadastro foi encontrado");
                            }
                            else
                            {
                                foreach (var pessoa in listaPessoas)
                                {
                                    pessoa.ExibirInformacoes();
                                }

                            }
                            Console.WriteLine("Pressione qualquer tecla para sair");
                            Console.ReadKey();
                            break;

                        case 0:
                            Console.WriteLine("Saindo do sistema...");
                            break;

                        default:
                            Console.WriteLine("Opção inválida");
                            break;
                    }
                }
            } while (opcao != 0);
        }catch (Exception ex)
        { 
            Console.WriteLine($"Ocorreu um erro {ex.Message}"); 
            Console.WriteLine("Pressione qualquer tecla para sair");
            Console.ReadKey();
        }
    }
}
