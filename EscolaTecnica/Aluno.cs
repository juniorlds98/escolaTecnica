namespace EscolaTecnica
{
    class Aluno : Pessoa
    {
        //Propriedade para armazenar o curso tecnico
        public string CursoTecnico {  get; set; }

        //Construtor da aluno que repassa o nome para o construtor da classe Pai (pessoa) usando a palavra chave base

        public Aluno(string nome, string cursoTecnico): base(nome)
        {
            cursoTecnico = cursoTecnico;
        }
        //Sobreescrever o método herdado da classe base para fornecer uma implementação especifica (polimorfismo)
        public override void ExibirInformacoes()
        {
            Console.WriteLine($"[ALUNO] : {Nome}, Curso: {CursoTecnico}");
        }
    }
}
