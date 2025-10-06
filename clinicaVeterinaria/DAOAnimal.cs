using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data; //import do mysql
using MySql.Data.MySqlClient;

namespace clinicaVeterinaria
{
    class DAOAnimal
    {
        public MySqlConnection conexao;//Criando uma chave para a classe MYSQLCONNECTION
        public string dados;
        public string comando;
        public int[] codigo;
        public string[] nome;
        public DateTime[] dtNascimento;
        public double[] peso;
        public int[] codigoRaca;
        public int[] codigoTutor;
        public int i;
        public int contador;
        public string msg;

        public DAOAnimal()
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

        public void Inserir(string nome, DateTime dtNascimento, double peso, int codigoRaca, int codigoTutor) 
        {
            try
            {
                dados = $"('','{nome}', '{dtNascimento}', '{peso}', '{codigoRaca}', '{codigoTutor}')";
                comando = $"Insert into animal(codigo, nome, dtNascimento, peso, codigoRaca, codigoTutor) values{dados}";
                //lançar os dados no banco
                MySqlCommand sql = new MySqlCommand(comando, conexao);
                string resultado = "" + sql.ExecuteNonQuery(); //comando de inserção/ações
                Console.WriteLine($"Inserido com sucesso! {resultado}"); // visualização do resultado
            }
            catch (Exception erro)
            {
                Console.WriteLine($"Algo deu errado!\n\n {erro}");
            }//fim catch
        }//fim inserir

        //método para preencher vetor
        public void PreencherVetor() 
        {
            string query = "select * from autor"; // comando sql para acesso aos dados
            //instanciar vetores
            codigo = new int[100];
            nome = new string[100];
            dtNascimento = new DateTime[100];
            peso = new double[100];
            codigoRaca = new int[100];
            codigoTutor = new int[100];

            //reafirmar que eu quero preencher com 0 e "" os vetores
            for (i = 0; i < 100; i++)
            {
                codigo[i] = 0;
                nome[i] = "";
                dtNascimento[i] = new DateTime();
                peso[i] = 0;
                codigoRaca[i] = 0;
                codigoTutor[i] = 0;
            }//fim for

            //executar o comando no BD
            MySqlCommand coletar = new MySqlCommand(query,conexao);
            //leitura dos dados do banco - por linha
            MySqlDataReader leitura = coletar.ExecuteReader();

            i = 0;
            contador = 0;
            //buscar os dados do banco e preencher o vetor
            while (leitura.Read())
            {
                codigo[i] = Convert.ToInt32(leitura["codigo"]);
                nome[i] = leitura["nome"] + "";
                dtNascimento[i] = Convert.ToDateTime(leitura["dtNascimento"]);
                peso[i] = Convert.ToDouble(leitura["peso"]);
                codigoRaca[i] = Convert.ToInt32(leitura["codigoRaca"]);
                codigoTutor[i] = Convert.ToInt32(leitura["codigoTutor"]);
                i++;//ande pelo vetor
                contador++;//contar exatamente quantos dados foram inseridos
            }//fim do while

            //fechar a leitura dos dados com o BD
            leitura.Close();
        }// fim do preencher

        public string ConsultarTudo()
        {
            //preencher o vetor
            PreencherVetor();
            msg = ""; // instanciando a variável
            for (i = 0; i < contador; i++)
            {
                msg += $"\n\nCódigo: {codigo[i]} \nNome: {nome[i]} \nData de Nascimento: {dtNascimento[i]} \nPeso: {peso[i]} \nCódigo Raça: {codigoRaca[i]} \nCódigo Tutor: {codigoTutor}";
            }// fim do for
            // mostrar todos os dados do BD
            return msg;
        }// fim do método

        public string ConsultarPorCodigo(int codigo)
        {
            PreencherVetor();
            msg = "";
            for (i = 0;i < contador; i++)
            {
                if (this.codigo[i] == codigo)
                {
                    msg = $"\nCódigo: {this.codigo[i]} \nNome: {nome[i]} \nData de Nascimento: {dtNascimento[i]} \nPeso: {peso[i]} \nCódigo Raça: {codigoRaca[i]} \nCódigo Tutor: {codigoTutor}";
                    return msg;
                }//fim if
            }//fim for
            return "\n\nCódigo informado não foi encontrado";
        }//fim método

        public string Atualizar(int codigo, string campo, string novoDado)
        {
            try
            {
                string query = $" update animal set {campo} = '{novoDado}' where código = '{codigo}'";
                //Executar o comando
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado atualizado com sucesso!";
            }
            catch (Exception erro)
            {
                return $"\nAlgo deu errado!\n\n {erro}";
            }// fim catch
        }//fim método

        public string Atualizar(int codigo, string campo, double novoDado)
        {
            try
            {
                string query = $" update animal set {campo} = '{novoDado}' where código = '{codigo}'";
                //Executar o comando
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado atualizado com sucesso!";
            }
            catch (Exception erro)
            {
                return $"\nAlgo deu errado!\n\n {erro}";
            }// fim catch
        }//fim método

        public string Atualizar(int codigo, string campo, DateTime novoDado)
        {
            try
            {
                string query = $" update animal set {campo} = '{novoDado}' where código = '{codigo}'";
                //Executar o comando
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado atualizado com sucesso!";
            }
            catch (Exception erro)
            {
                return $"\nAlgo deu errado!\n\n {erro}";
            }// fim catch
        }//fim método

        public string Deletar(int codigo)
        {
            try
            {
                string query = $"delete from animal where codigo = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado excluído!";
            }
            catch (Exception erro)
            {
                return $"Algo deu errado\n\n {erro}";
            }
        }



    }// fim classe
}// fim projeto
