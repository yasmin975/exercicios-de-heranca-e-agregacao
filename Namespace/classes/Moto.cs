using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using veiculoSenai;

namespace MotoSenai
{
    public class Moto: Veiculo
    {
        public int ano;
        public string marca;
        public double preco;

        public void ExibirMoto()
        {
            Console.WriteLine($"Moto: {marca} - Ano: {ano} - Preço: {preco}");
            ExibirVeiculo();
        }
    }
}
