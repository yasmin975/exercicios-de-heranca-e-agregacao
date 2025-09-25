using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using escolaSenai;
using AlunosSenai;

namespace prefessorSenai
{ 
    public class professor: Escola
    {
        public string nome;
        public int idade;
        public string materia;
        public Alunos alunos;

        public void ExibirProfessor()
        {
            Console.WriteLine($"Professor: {nome} - Idade ; {idade} - Matéria: {materia}");
            Console.WriteLine($"Aluno: {alunos.nome} - Idade: {alunos.idade}");
            ExibirEscola();
            
        }

           
    }
}
