using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clinicaVeterinaria
{
    class ControlRaca
    {
        private DAORaca dao;

        public ControlRaca()
        {
            this.dao = new DAORaca();
        }//fim do construtor

        public ControlRaca(string descricao, string especie)
        {
            this.dao = new DAORaca();
            this.dao.Inserir(descricao, especie);
        }//fim construtor

        public void Imprimir()
        {
            this.dao = new DAORaca();
            Console.WriteLine(this.dao.ConsultarTudo());
        }//fim imprimir
        
        public void ConsultarPorCódigo()
        {
            this.dao = new DAORaca();
            Console.WriteLine("Informe o código que deseja consultar: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.ConsultarPorCodigo(codigo));
        }

        public void Atualizar()
        {
            //criar a instância do BD
            this.dao = new DAORaca();

            Console.WriteLine("Informe o código do campo que deseja atualizar: " +
                              "\n1. Descrição " +
                              "\n2. Espécie");
            int escolha = Convert.ToInt32(Console.ReadLine());
            //coletar o código
            Console.WriteLine("Informe o código de onde vai atualizar");
            int codigo = Convert.ToInt32(Console.ReadLine());

            //pequeno escolha
            switch (escolha)
            {
                case 1:
                    Console.WriteLine("\n\nAtualizar Descrição");
                    //nova descrição
                    Console.WriteLine("Informe a nova descrição: ");
                    string descricao = Console.ReadLine();
                    //atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "descrição", descricao));
                    break;
                case 2:
                    Console.WriteLine("\n\nAtualizar Espécie");
                    //nova espécie
                    Console.WriteLine("Informe a nova Espécie: ");
                    string especie = Console.ReadLine();
                    //atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "espécie", especie));
                    break;
                default:
                    Console.WriteLine("Impossível atualizar, algo deu errado!");
                    break;
            }//fim método
        }//fim atualizar

        public void Excluir()
        {
            this.dao = new DAORaca();

            Console.WriteLine("Informe o código que deseja excluir: ");
            int codigo = Convert.ToInt32(Console.ReadLine());

            //chama o método para excluir
            Console.WriteLine(this.dao.Deletar(codigo));
        }// fim excluir
    }// fim classe
}//fim projeto
