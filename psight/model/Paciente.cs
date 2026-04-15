namespace psight.model
{
    public class Paciente : Usuario
    {
        private string convenio;
        private string numeroCarteirinha;
        private int frequenciaSessao;
        private string modalidadeSessao;

        private bool ativo;

        

        public Paciente(string nome, string email, string telefone, string convenio,
            string numeroCarteirinha, int frequenciaSessao, string modalidadeSessao,
            bool ativo) : base(nome, email, telefone)
        {
            this.convenio = convenio;
            this.numeroCarteirinha = numeroCarteirinha;
            this.frequenciaSessao = 0;
            this.modalidadeSessao = string.Empty;


            validarFrequenciaSessao = frequenciaSessao;
            validarModalidadeSessao = modalidadeSessao;

            this.ativo = ativo; 
            validarAtivo = ativo;

        }


        public bool validarAtivo
        {
            //get = CONSULTA o valor inicializado na variável
            get => ativo;

            set
            {
                /* Este value que é verificado na condição abaixo foi enviado pelo usuário como parâmetro do construtor */
                if (value != true)
                {
                    Console.WriteLine("Este paciente não se encontra ativo.");
                    return;
                }

                ativo = true;
            }
        }


        public string validarModalidadeSessao
        {
            //get = CONSULTA o valor
            get => modalidadeSessao;

            //set = MODIFICA o valor
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("A informação de modalidade da sessão é obrigatória!");
                    return;
                }
                modalidadeSessao = value;
            }
        }

        public int validarFrequenciaSessao
        {
            get => frequenciaSessao;

            set
            {
                if (value <= 0)

                {
                    Console.WriteLine("A frequência deve ser, no mínimo, diária");
                    return;

                }
                frequenciaSessao = value;
            }
        }

        public void exibirDados()
        {
            base.exibirDados();
            Console.WriteLine($"Convênio: {convenio}");
            Console.WriteLine($"Nº da carteirinha: {numeroCarteirinha}");
            Console.WriteLine($"Frequência da sessão: De {frequenciaSessao} em {frequenciaSessao} dias");
            Console.WriteLine($"Modalidade: {modalidadeSessao}");
            if (ativo == true)
            {
                Console.WriteLine($"Paciente ativo: Sim");
            }
            else
            {
                Console.WriteLine($"Paciente ativo: Não");
            }
        }
    }
}
