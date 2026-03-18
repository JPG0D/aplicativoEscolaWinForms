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
    public partial class AlterarAlunos : Form
    {
        Aluno alunoEditar;
        public AlterarAlunos(Aluno alunoAlterar)
        {
            InitializeComponent();

            txtNomeEstudante.Text = alunoAlterar.nomeAluno;
            txtDataNascimentoAluno.Text = alunoAlterar.dataNascimentoAluno;
            txtNomeResponsavel.Text = alunoAlterar.nomeResponsavel;
            txtDataNascimentoResponsavel = alunoAlterar.dataNascimentoResponsavel;
            txtCpfResponsavel.Text = alunoAlterar._cpfResponsavel;
            txtTelefoneResponsavel = alunoAlterar_telefoneResponsavel;
            Console.WriteLine("Nome do Aluno na alterar aluno: " + alunoAlterar.nomeAluno);
            alunoEditar = alunoAlterar;
            Console.WriteLine("Id do Aluno na alterar aluno; " + alunoEditar._idAluno);

        }
    }
}
