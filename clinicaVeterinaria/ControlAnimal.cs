using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clinicaVeterinaria
{
    class ControlAnimal
    {
        private DAOAnimal dao;

        public ControlAnimal() 
        {
            dao = new DAOAnimal();
        }// fim construtor

        public ControlAnimal(string nome, DateTime dtNascimento, double peso, int codigoRaca, int codigoTutor)
        {
            this.dao = new DAOAnimal();
            this.dao.Inserir(nome, dtNascimento, peso, codigoRaca, codigoTutor);
        }// fim construtor

        public void Imprimir()
        {
            this.dao = new DAOAnimal();
            Console.WriteLine(this.dao.ConsultarTudo());
        }//fim imprimir

        public void ConsultarPorCodigo()
        {
            this.dao = new DAOAnimal();
            Console.WriteLine("Informe o código que deseja consultar");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.ConsultarPorCodigo(codigo));
        }

        public void Atualizar() 
        {
            //criar a instândia do BD
            this.dao = new DAOAnimal();

            Console.WriteLine("Informe o código do campo que deseja atualizar: " +
                              "\n1. Nome " +
                              "\n2. Data de Nascimento " +
                              "\n3. Peso ");
            int escolha = Convert.ToInt32(Console.ReadLine());
            //coletar o código
            Console.WriteLine("Informe o código de onde vai atualizar");
            int codigo = Convert.ToInt32(Console.ReadLine());

            //pequeno escolha
            switch (escolha)
            {
                case 1:
                    Console.WriteLine("\n\nAtualizar nome");
                    //nova descrição
                    Console.WriteLine("Informe o novo nome: ");
                    string nome = Console.ReadLine();
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "nome", nome));
                    break;

                case 2:
                    Console.WriteLine("Atualizar Data de Nascimento");
                    //nova descrição
                    Console.WriteLine("Informe a nova Data de Nascimento: ");
                    DateTime dtNascimento = Convert.ToDateTime(Console.ReadLine());
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "dtNascimento", dtNascimento));
                    break;

                case 3:
                    Console.WriteLine("Atualizar peso");
                    //nova descrição
                    Console.WriteLine("Informe o novo peso: ");
                    double peso = Convert.ToDouble(Console.ReadLine());
                    //atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "peso", peso));
                    break;
                default:
                    Console.WriteLine("Impossível atualizar, algo deu errado!");
                    break;
            }// fim método
        }//fim atualizar

        public void Excluir()
        {
            this.dao = new DAOAnimal();

            Console.WriteLine("Informe o código que deseja excluir: ");
            int codigo = Convert.ToInt32(Console.ReadLine());

            //chamo o método para excluir
            Console.WriteLine(this.dao.Deletar(codigo));
        }// fim excluir
    }// fim classe
}// fim projeto
