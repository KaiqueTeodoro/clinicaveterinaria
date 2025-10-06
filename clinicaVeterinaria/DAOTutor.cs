using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data; //import do mysql
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto.Engines;


namespace clinicaVeterinaria
{
    class DAOTutor
    {
        public MySqlConnection conexao;// criando uma chave para a classe MysqlConnection
        public string dados;
        public string comando;
        public int[] codigo;
        public string[] nome;
        public long[] cpf;
        public string[] telefone;
        public int[] codigoEndereco;
        public int i;
        public int contador;
        public string msg;

        public DAOTutor()
        {
            //conectar com o banco
            conexao = new MySqlConnection("server=localhost;DataBase=clinicaveterinaria;Uid=root;Password=;Convert Zero DataTime = True");
            try
            {
                conexao.Open();//tenta abrir a conexao com o BD
                Console.WriteLine("Conectado com sucesso!");
            }
            catch (Exception erro)
            {
                Console.WriteLine($"Algo deu errado!\n\n {erro}");
                conexao.Close(); //fechar a conexao
            }// fim try catch
        }// fim construtor

        public void Inserir(string nome, long cpf, string telefone, int codigoEndereco)
        {
            try
            {
                dados = $"('', '{nome}', '{cpf}', '{telefone}', '{codigoEndereco}')";
                comando = $"Insert into tutor(codigo, nome, cpf, telefone, codigoEndereco) values{dados}";
                //lançar os dados no banco
                MySqlCommand sql = new MySqlCommand(comando, conexao);
                string resultado = "" + sql.ExecuteNonQuery();// comando de inserção/ações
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
            string query = "select * from tutor";// comando sql para acesso aos dados
            // instanciar os vetores
            codigo = new int[100];
            nome = new string[100];
            cpf = new long[100];
            telefone = new string[100];
            codigoEndereco = new int[100];

            //reafirmar que eu quero preencher com 0 e "" os vetores
            for (i = 0; i < 100; i++)
            {
                codigo[i] = 0;
                nome[i] = "";
                cpf[i] = 0;
                telefone[i] = "";
                codigoEndereco[i] = 0;
            }//fim for

            //Executar o comando no BD
            MySqlCommand coletar = new MySqlCommand(query, conexao);
            //Leitura dos dados do banco - por linha
            MySqlDataReader leitura = coletar.ExecuteReader();

            i = 0;
            contador = 0;
            //buscar os dados do banco e preencher o vetor
            while (leitura.Read())
            {
                codigo[i] = Convert.ToInt32(leitura["codigo"]);
                nome[i] = leitura["nome"] + "";
                cpf[i] = Convert.ToInt64(leitura["cpf"]);
                telefone[i] = leitura["telefone"] + "";
                codigoEndereco[i] = Convert.ToInt32(leitura["codigoEndereco"]);
                i++;// ande pelo vetor
                contador++;// contar exatamente quantos dados foram inseridos
            }//fim while

            //fechar a leitura dos dados com o BD
            leitura.Close();
        }//fim método

        public string ConsultarTudo()
        {
            //preencher o vetor
            PreencherVetor();
            msg = "";//instanciando a variável
            for (i = 0; i < contador; i++)
            {
                msg += $"\n\nCódigo: {codigo[i]} \nNome: {nome[i]} \nCpf: {cpf} \nTelefone: {telefone} \nCódigoEndereço: {codigoEndereco}";
            }//fim for
            //mostrar todos os dados do BD
            return msg;
        }//fim método

        public string ConsultarPorCodigo(int codigo)
        {
            PreencherVetor();
            msg = "";
            for (i = 0;i < contador; i++)
            {
                if (this.codigo[i] == codigo)
                {
                    msg = $"\nCódigo: {this.codigo[i]} \nNome: {nome[i]} \nCpf: {cpf[i]} \nTelefone: {telefone[i]} \nCódigoEndereço: {codigoEndereco[i]}";
                    return msg;
                }// fim if
            }// fim for
            return "\n\nCódigo informado não foi encontrado!";
        }//fim método

        public string Atualizar(int codigo, string campo, string novoDado)
        {
            try
            {
                string query = $"update tutor set {campo} = '{novoDado}' where codigo = '{codigo}'";
                //executar o comando
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado atualizado com sucesso!";
            }
            catch (Exception erro)
            {
                return $"\nAlgo deu errado!\n\n {erro}";
            }//fim try catch
        }//fim método

        public string Atualizar(int codigo, string campo, long novoDado)
        {
            try
            {
                string query = $"update tutor set {campo} = '{novoDado}' where codigo = '{codigo}'";
                //executar o comando
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado atualizado com sucesso!";
            }
            catch (Exception erro)
            {
                return $"\nAlgo deu errado!\n\n {erro}";
            }//fim try catch
        }//fim método

        public string Deletar(int codigo)
        {
            try
            {
                string query = $"delete from tutor where codigo = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado excluído!";
            }
            catch(Exception erro)
            {
                return $"Algo deu errado\n\n {erro}";
            }// fim try catch
        }//fim método
    }//fim da classe
}// fim projeto 
