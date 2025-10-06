using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace clinicaVeterinaria
{
    class ControlTutor
    {
        private DAOTutor dao;

        public ControlTutor()
        {
            this.dao = new DAOTutor();
        }//fim construtor

        public ControlTutor(string nome, long cpf, string telefone, int codigoEndereco)
        {
            this.dao = new DAOTutor();
            this.dao.Inserir(nome, cpf, telefone, codigoEndereco);
        }//fim construtor

        public void Imprimir()
        {
            this.dao = new DAOTutor();
            Console.WriteLine(this.dao.ConsultarTudo());
        }//fim imprimir

        public void ConsultarPorCodigo()
        {
            this.dao = new DAOTutor();
            Console.WriteLine("Informe o código que deseja consultar: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.ConsultarPorCodigo(codigo));
        }//fim imprimir

        public void Atualizar()
        {
            //criar a instância do BD
            this.dao = new DAOTutor();

            Console.WriteLine("Informe o código do campo que deseja atualizar: " +
                              "\n1. Nome " +
                              "\n2. cpf " +
                              "\n3. Telefone ");
            int escolha = Convert.ToInt32(Console.ReadLine());
            //coletar o código
            Console.WriteLine("Informe o código de onde vai atualizar");
            int codigo = Convert.ToInt32(Console.ReadLine());

            //pequeno escolha
            switch (escolha)
            {
                case 1:
                    Console.WriteLine("\n\nAtualizar Nome");
                    //nova descrição
                    Console.WriteLine("Informe o novo nome: ");
                    string nome = Console.ReadLine();
                    //atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "nome", nome));
                    break;
                case 2:
                    Console.WriteLine("\n\nAtualizar cpf");
                    //nova descrição
                    Console.WriteLine("Informe o novo cpf: ");
                    long cpf = Convert.ToInt64(Console.ReadLine());
                    //atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "cpf", cpf));
                    break;
                case 3:
                    Console.WriteLine("\n\nAtualizar Telefone");
                    //nova descrição
                    Console.WriteLine("Informe o novo telefone: ");
                    string telefone = Console.ReadLine();
                    //atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "telefone", telefone));
                    break;
                default:
                    Console.WriteLine("Impossível atualizar, algo deu errado");
                    break;
            }// fim método
        }

            public void Excluir()
            {
            this.dao = new DAOTutor();

            Console.WriteLine("Informe o código que deseja excluir: ");
            int codigo = Convert.ToInt32(Console.ReadLine());

            //chamo o método para excluir
            Console.WriteLine(this.dao.Deletar(codigo));     
            }//fim excluir
    }//fim classe
}//fim projeto
