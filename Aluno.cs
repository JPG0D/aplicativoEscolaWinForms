using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AplicativoEscola
{
    internal class Aluno
    {
        public string nomeAluno {  get; set; }
        public string dataNascimentoAluno { get; set; }
        public string nomeResponsavel { get; set; }
        public string dataNascimentoResponsavel { get; set; }
        public string turmas {  get; set; }
        public string _idAluno { get; set; }
        public string _telefoneResponsavel { get; private set; }
        public string _cpfResponsavel { get; private set; }
        public Aluno(string nomeAlunofrm,string dataNascimentoAlunofrm,string nomeResponsavelfrm,string dataNascimentoResponsavelfrm,string _telefoneResponsavelfrm,string _cpfResponsavelfrm)
        {
            nomeAluno = nomeAlunofrm;
            dataNascimentoAluno = dataNascimentoAlunofrm;
            nomeResponsavel = nomeResponsavelfrm;
            dataNascimentoResponsavel = dataNascimentoResponsavelfrm;
            _telefoneResponsavel = _telefoneResponsavelfrm;
            _cpfResponsavel = _cpfResponsavelfrm;
        }
        public void CadastrarAluno()
        {
            try
        }
        
    }
   
}
