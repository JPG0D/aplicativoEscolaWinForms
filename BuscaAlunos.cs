using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AplicativoEscola
{
    public partial class BuscaAlunos : Form
    {
        Conexao conexao = new Conexao();
        string sql;
        MySqlCommand comando;
        string nomeAluno, dataNascimentoAluno, nomeResponsavel, dataNascimentoResponsavel, idAluno, telefoneResponsavel, cpfResponsavel;
       
        public BuscaAlunos()
        { 
            InitializeComponent();
        }

        private void BuscaAlunos_Load(object sender, EventArgs e)
        {
            ListarAlunos();
        }
        private void FormatarTopoTabela()
        {
            gridAlunos.Columns[0].HeaderText = "Nome do Aluno";
            gridAlunos.Columns[1].HeaderText = "Data de Nasc. Aluno";
            gridAlunos.Columns[2].HeaderText = "Nome do Responsável";
            gridAlunos.Columns[3].HeaderText = "Data Nasc. Resp.";
            gridAlunos.Columns[4].HeaderText = "Telefone";
            gridAlunos.Columns[5].HeaderText = "CPF Resp.";
            gridAlunos.Columns[6].HeaderText = "Turmas";
            gridAlunos.Columns[7].HeaderText = "Id Aluno";
        }
        private void ListarAlunos()
        {
            try
            {
                conexao.abrirConexao();
                sql = "SELECT * FROM aluno ORDER BY nomeAluno ASC";
                comando = new MySqlCommand(sql, conexao.conexao);
                MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
                adapter.SelectCommand = comando;
                DataTable tabela = new DataTable();
                adapter.Fill(tabela);
                gridAlunos.DataSource = tabela;
                conexao.fecharConexao();
                FormatarTopoTabela();
            }
            catch (Exception ex)
            {
                MessageBox.Show ("Erro" + ex.Message);
            }
        }

        private void gridAlunos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            nomeAluno = gridAlunos.CurrentRow.Cells[0].Value.ToString();
            idAluno = gridAlunos.CurrentRow.Cells[7].Value.ToString();
            dataNascimentoAluno = gridAlunos.CurrentRow.Cells[1].Value.ToString();
            nomeResponsavel = gridAlunos.CurrentRow.Cells[2].Value.ToString();
            dataNascimentoResponsavel = gridAlunos.CurrentRow.Cells[3].Value.ToString();
            telefoneResponsavel = gridAlunos.CurrentRow.Cells[4].Value.ToString();
            cpfResponsavel = gridAlunos.CurrentRow.Cells[5].Value.ToString();

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Aluno alunoSelecionado = new Aluno(nomeAluno, dataNascimentoAluno, nomeResponsavel, dataNascimentoResponsavel, telefoneResponsavel, cpfResponsavel);
            alunoSelecionado._idAluno = idAluno;
            AlterarAlunos editarAluno = new AlterarAlunos(alunoSelecionado);
            editarAluno.ShowDialog();
            editarAluno.Focus();
            editarAluno.Dispose();
            ListarAlunos();
            


        }
    }
}
