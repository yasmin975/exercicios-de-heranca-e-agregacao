using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace veiculoSenai
{
    public class Veiculo
    {
        public int qntdPneu;
        public int Potencia;

        public void ExibirVeiculo()
        {
            Console.WriteLine($"Quantidade de pneu: {qntdPneu} - Potencia: {Potencia}");
        }
    }
}
