using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AlunosSenai;
using prefessorSenai;
using escolaSenai;
using CarroSenai;
using MotoSenai;
using veiculoSenai;

namespace Program
{
    class program
    { 
    
        static void Main(string[] args)
        {

            //Alunos a = new Alunos();
            //a.idade = 20;
            //a.nome = "João";


            //professor p = new professor();
            //p.idade = 30;
            //p.nome = "Jessica";
            //p.materia = "Historia";
            //p.cidade = "Sao Joao da Boa Vista";
            //p.numero = 592;
            //p.alunos = a;
            //p.ExibirProfessor();

            Moto m = new Moto();
            m.marca = "Fiat";
            m.preco = 5.000;
            m.ano = 2025;
            m.qntdPneu = 2;
            m.Potencia = 300;
            m.ExibirMoto();

            Carro c = new Carro();
            c.moto = m;
            c.marca = "Chevrolet";
            c.ano = 2000;
            c.preco = 13.000;
            c.qntdPneu = 4;
            c.Potencia = 3000;
            c.ExibirCarro();

            
        }
    }

}
