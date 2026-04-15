namespace psight.model
{
    public class Secretaria : Usuario
    {
        private string ramal;


        public Secretaria(string nome, string email, string telefone, string ramal) : base(nome, email, telefone)
        {
            this.ramal = ramal;
        }

        public void exibirDados()
        {
            base.exibirDados();
            Console.WriteLine($"Ramal: {ramal}");
        }
    }
}
