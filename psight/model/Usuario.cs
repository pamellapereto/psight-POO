namespace psight.model
{
    public class Usuario
    {
        private string nome;
        private string email;
        private string telefone;

        /* Encapsulamento: encapsula a variável declarada em um método que validará o
         seu valor. Por exemplo: se a variável nome precisa, OBRIGATORIAMENTE, receber
        um valor, portanto, ela será encapsulada em um método que garanta que seu valor
        NÃO PODE ser vazio. Caso esta validação seja respeitada, o valor da variável
        nome é retornado para, então, ser armazenado como atributo do objeto


        /*Método get e set*/
        public string validarNome
        {
            //get = CONSULTA o valor
            get => nome;

            //set = MODIFICA o valor
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("A informação nome é obrigatória!");
                    return;
                }
                nome = value;
            }
        }

        /*Método CONSTRUTOR: executado quando necessário
         materializar um objeto*/
        public Usuario(string nome, string email,
            string telefone)
        {
            this.nome = string.Empty;

            this.email = email;
            this.telefone = telefone;


            validarNome = nome;
        }

        //Método para exibir dados
        public void exibirDados()
        {
                                
            Console.WriteLine($"Nome completo: {nome}");
            Console.WriteLine($"E-mail: {email}");
            Console.WriteLine($"Telefone: {telefone}");
        }

    }
}
