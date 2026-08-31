
namespace EscolaTecnica
{
    class Professor : Pessoa
    {
        public String Disciplina {  get; set; }
    
        public Professor(string nome, string disciplina): base(nome)
        {
            Disciplina = disciplina;
        }

        public override void ExibirInformacoes()
        {
            Console.WriteLine($"[PROFESSOR]: Nome: {Nome}, Disciplina:{Disciplina}");
        }
    }
}
