using psight.model;

namespace psight
{

    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("==================================");
            Console.WriteLine("PSIGHT - DEMONSTRAÇÃO DE POO EM C#");
            Console.WriteLine("==================================\n");


            Console.WriteLine("=== CONCEITO 1. ABSTRAÇÃO, HERANÇA E " +
                            "MODIFICADORES DE ACESSO ===\n");

            /* Definição de objeto: classe materializada (ou seja,
               objeto é uma instância da classe) */

            //Classe  //Objeto    //Método CONSTRUTOR
            Profissional profissional = new Profissional(
            "José Roberto",
            "jose@gmail.com",
            "15964265637",
            "3545324"
            );


            Paciente paciente = new Paciente(
              "Pamella Pereto",
              "pamella@gmail.com",
              "119450637859",
              "Porto Saúde",
              "65465465",
               7,
              "Presencial",
                false
             );


            Secretaria secretaria = new Secretaria(
                "Livia Campos",
                "livia@gmail.com",
                "15964265637",
                "2");


            profissional.exibirDados();
            paciente.exibirDados();
            //Motivo dos dados da secretararia não terem aparecido: eu NÃO pedi para serem exibidos no terminal

        }
    }
}

