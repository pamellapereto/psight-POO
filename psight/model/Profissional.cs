namespace psight.model
{
    /*Herança: classe se extende a partir de outra e herda
     * seus atributos e métodos*/
    public class Profissional : Usuario
    {

        private string CIP;

        public Profissional(string nome, string email,
            string telefone, string CIP) :
            base(nome, email, telefone)
        { 
            this.CIP = CIP;
        }

        public void exibirDados()
        {
            base.exibirDados();
            Console.WriteLine($"CIP: {CIP}\n");
        }
    }
}
