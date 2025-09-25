using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using veiculoSenai;
using MotoSenai;

namespace CarroSenai
{
    public class Carro: Veiculo
    {
        public int ano;
        public string marca;
        public double preco;
        public Moto moto;

        public void ExibirCarro()
        {
            Console.WriteLine($"Carro: {marca} - Ano: {ano} - Preço: {preco}");
            Console.WriteLine($"Moto: {moto.marca} - Preço: {moto.preco} - Ano: {moto.ano}");
            ExibirVeiculo();

        }
    }
}
