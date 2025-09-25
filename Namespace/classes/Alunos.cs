using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using prefessorSenai;


namespace AlunosSenai
{
    public class Alunos
    {
        public int idade;
        public string nome;
        public professor p;

        public void ExibirAluno()
        {
            Console.WriteLine($"Nome: {nome} - Idade: {idade}, Professor: {p.nome} - Idade: {p.idade} - Materia: {p.materia}");
            p.ExibirProfessor();
        }
        
    }

}
