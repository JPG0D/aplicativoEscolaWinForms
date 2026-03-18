using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AplicativoEscola
{
    public partial class Login : Form
    {
        Conexao conexao = new Conexao();
        string sql;
        MySqlCommand comando;
        public Login()
        {
            InitializeComponent();
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtSenha_TextChanged(object sender, EventArgs e)
        {

        }

        private void lklCadastrar_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Cadastro telaCadastro = new Cadastro();
            telaCadastro.ShowDialog();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                conexao.abrirConexao();
                sql = "SELECT * FROM professor WHERE usuario = @usuario AND senha = @senha";
                comando = new MySqlCommand(sql, conexao.conexao);
                MySqlDataReader reader;
                MySqlDataAdapter adapter = new MySqlDataAdapter();
                adapter.SelectCommand = comando;
                comando.Parameters.AddWithValue("@usuario", txtUsuario.Text);
                comando.Parameters.AddWithValue("senha", txtSenha.Text);
                reader = comando.ExecuteReader();

                if (reader.Read())
                {
                    Console.WriteLine($"ID: {reader["id"]} - Nome: {reader["nome"]}");
                    Principal telaPrincipal = new Principal();
                    telaPrincipal.ShowDialog();

                }
                else
                {
                    conexao.fecharConexao();
                }


            }
            catch (Exception ex) 
            {
                MessageBox.Show("erro" + ex.Message);
            }
        }
    }
}
