using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data; //import do mysql
using MySql.Data.MySqlClient;

namespace clinicaVeterinaria
{
    class DAORaca
    {
        public MySqlConnection conexao;//Criando uma chave para a classe MYSQLCONNECTION
        public string dados;
        public string comando;
        public int[] codigo;
        public string[] descricao;
        public string[] especie;
        public int i;
        public int contador;
        public string msg;

    public DAORaca()
        {
            //conectar com o banco
            conexao = new MySqlConnection("server=localhost;Database=clinicaveterinaria;Uid=root;Passrord=;Convert Zero DateTime=True");
            try
            {
                conexao.Open();//tenta abrir a conexão com o BD;
                Console.WriteLine("Conectado com sucesso!");
            }
            catch (Exception erro)
            {
                Console.WriteLine($"Algo deu errado!\n\n {erro}");
                conexao.Close();//fechar a conexão
            }// fim try_catch
        }//fim construtor

        public void Inserir(string descricao, string especie)
        {
            try
            {
                dados = $"('', '{descricao}', '{especie}')";
                comando = $"Insert into raca(codigo, descricao, especie) values{dados}";
                //lançar os dados no banco
                MySqlCommand sql = new MySqlCommand(comando, conexao);
                string resultado = "" + sql.ExecuteNonQuery(); // comando de inserção/ações
                Console.WriteLine($"INserido com sucesso! {resultado}"); // visualização do resultado
            }
            catch (Exception erro)
            {
                Console.WriteLine($"Algo deu errado!\n\n {erro}");
            }// fim catch
        }// fim inserir

        // método para preencher vetor
        public void PreencherVetor()
        {
            string query = "select * from raca"; // comando sql para acesso aos dados
            //instanciar os vetores
            codigo = new int[100];
            descricao = new string[100];
            especie = new string[100];

            //reafirmar que eu quero preencher com 0 e "" os vetores
            for (i = 0; i < 100; i++)
            {
                codigo[i] = 0;
                descricao[i] = "";
                especie[i] = "";
            }// fim for

            //executar o comando no bd
            MySqlCommand coletar = new MySqlCommand(query, conexao);
            // leitura dos dados do banco - por linha
            MySqlDataReader leitura = coletar.ExecuteReader();

            i = 0;
            contador = 0;
            //buscar os dados do banco e preencher o vetor
            while (leitura.Read())
            {
                codigo[i] = Convert.ToInt32(leitura["codigo"]);
                descricao[i] = leitura["descricao"] + "";
                especie[i] = leitura["especie"] + "";
                i++;// anda pelo vetor
                contador++;//contar exatamente quantos dados foram inseridos
            }//fim while

            //fechar a leitura dos dados com o banco de dados
            leitura.Close();
        }// fim do método

        public string ConsultarTudo()
        {
            //preencher vetor
            PreencherVetor();
            msg = ""; // instanciando a variável
            for (i = 0; i < contador; i++)
            {
                msg += $"\n\nCódigo: {codigo[i]} \nDescrição: {descricao[i]} \nEspécie: {especie[i]}";
            }//fim for
            //mostrar todos os dados do bd
            return msg;
        }//fim do método

        public string ConsultarPorCodigo(int codigo)
        {
            PreencherVetor();
            msg = "";
            for(i = 0;i < contador; i++)
            {
                if (this.codigo[i] == codigo)
                {
                    msg = $"\nCódigo: {this.codigo[i]} \nDescrição: {descricao[i]} \nEspécie: {especie[i]}";
                    return msg;
                }//fim if
            }//fim for
            return "\n\nCódigo informado não foi encontrado!";
        }//fim do método

        public string Atualizar(int codigo, string campo, string novoDado)
        {
            try
            {
                string query = $"update raca set {campo} = '{novoDado}' where codigo = '{codigo}'";
                //executar o comando
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado atualizado com sucesso";
            }
            catch (Exception erro)
            {
                return $"\nAlgo deu errado!\n\n {erro}";
            }//fim catch
        }//fim método

        public string Deletar(int codigo)
        {
            try
            {
                string query = $"delete from raca where codigo = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado excluído!";
            }
            catch (Exception erro)
            {
                return $"Algo deu errado\n\n {erro}";
            }// fim try
        }//fim método
    }//fim classe
}
