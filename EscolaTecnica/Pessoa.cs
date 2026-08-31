namespace EscolaTecnica
{
    //Clase abstrata, serve como modelo base que não pode ser instanciada
    public static class Pessoa
    {
        //Campo privado para armazenar o nome de forma protegida (encapsulamento)
        //Recebe o dado real
        private string nome;

        //(Prioridade) publica para acessar e modificar o campo privado de maneira
        //Controlada e segura (encapsulamento)
        public string Nome
        {
            get { return nome;}
            set { nome = value;}
        }

        //Construtor da classe base pessoa para inicializar o atributo nome

        public Pessoa(string nome)
        {
            Nome = nome;
        }

        //Método virtual (Polímorfismo) define um comportamento padrão passivel a sobreescrita
        public virtual void ExibirInformacoes()
        {
            Console.WriteLine($"Nome:{Nome }");
        }

    }
}
