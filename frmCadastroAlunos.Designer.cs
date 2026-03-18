namespace AplicativoEscola
{
    partial class frmCadastroAlunos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtCadastroNomeAluno = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTelefoneResponsavel = new System.Windows.Forms.MaskedTextBox();
            this.txtDataNascimentoAluno = new System.Windows.Forms.MaskedTextBox();
            this.txtCPFAluno = new System.Windows.Forms.MaskedTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtCadastroNomeResponsavel = new System.Windows.Forms.TextBox();
            this.txtCPFResponsavel = new System.Windows.Forms.MaskedTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtCadastroNomeAluno
            // 
            this.txtCadastroNomeAluno.Location = new System.Drawing.Point(166, 127);
            this.txtCadastroNomeAluno.Name = "txtCadastroNomeAluno";
            this.txtCadastroNomeAluno.Size = new System.Drawing.Size(251, 20);
            this.txtCadastroNomeAluno.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 134);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nome do aluno:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(30, 290);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(105, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Data de nascimento:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(30, 329);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(130, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Telefone do responsável: ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(30, 212);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(74, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "CPF do aluno:";
            // 
            // txtTelefoneResponsavel
            // 
            this.txtTelefoneResponsavel.Location = new System.Drawing.Point(166, 326);
            this.txtTelefoneResponsavel.Mask = "(00)00000-0000";
            this.txtTelefoneResponsavel.Name = "txtTelefoneResponsavel";
            this.txtTelefoneResponsavel.Size = new System.Drawing.Size(100, 20);
            this.txtTelefoneResponsavel.TabIndex = 10;
            // 
            // txtDataNascimentoAluno
            // 
            this.txtDataNascimentoAluno.Location = new System.Drawing.Point(166, 287);
            this.txtDataNascimentoAluno.Mask = "00/00/0000";
            this.txtDataNascimentoAluno.Name = "txtDataNascimentoAluno";
            this.txtDataNascimentoAluno.Size = new System.Drawing.Size(100, 20);
            this.txtDataNascimentoAluno.TabIndex = 11;
            this.txtDataNascimentoAluno.ValidatingType = typeof(System.DateTime);
            // 
            // txtCPFAluno
            // 
            this.txtCPFAluno.Location = new System.Drawing.Point(166, 205);
            this.txtCPFAluno.Mask = "000.000.000-00";
            this.txtCPFAluno.Name = "txtCPFAluno";
            this.txtCPFAluno.Size = new System.Drawing.Size(100, 20);
            this.txtCPFAluno.TabIndex = 12;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(20, 22);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(269, 31);
            this.label8.TabIndex = 18;
            this.label8.Text = "Cadastrar um aluno";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(30, 173);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(118, 13);
            this.label9.TabIndex = 20;
            this.label9.Text = "Nome do Responsável:";
            // 
            // txtCadastroNomeResponsavel
            // 
            this.txtCadastroNomeResponsavel.Location = new System.Drawing.Point(166, 166);
            this.txtCadastroNomeResponsavel.Name = "txtCadastroNomeResponsavel";
            this.txtCadastroNomeResponsavel.Size = new System.Drawing.Size(251, 20);
            this.txtCadastroNomeResponsavel.TabIndex = 19;
            // 
            // txtCPFResponsavel
            // 
            this.txtCPFResponsavel.Location = new System.Drawing.Point(166, 248);
            this.txtCPFResponsavel.Mask = "000.000.000-00";
            this.txtCPFResponsavel.Name = "txtCPFResponsavel";
            this.txtCPFResponsavel.Size = new System.Drawing.Size(100, 20);
            this.txtCPFResponsavel.TabIndex = 22;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 251);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 13);
            this.label2.TabIndex = 21;
            this.label2.Text = "CPF do Responsável:";
            // 
            // frmCadastroAlunos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtCPFResponsavel);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtCadastroNomeResponsavel);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtCPFAluno);
            this.Controls.Add(this.txtDataNascimentoAluno);
            this.Controls.Add(this.txtTelefoneResponsavel);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtCadastroNomeAluno);
            this.Name = "frmCadastroAlunos";
            this.Text = "Cadastro Alunos";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtCadastroNomeAluno;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.MaskedTextBox txtTelefoneResponsavel;
        private System.Windows.Forms.MaskedTextBox txtDataNascimentoAluno;
        private System.Windows.Forms.MaskedTextBox txtCPFAluno;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtCadastroNomeResponsavel;
        private System.Windows.Forms.MaskedTextBox txtCPFResponsavel;
        private System.Windows.Forms.Label label2;
    }
}