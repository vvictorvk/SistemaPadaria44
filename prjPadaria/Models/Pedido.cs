using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using prjPadaria.models;

namespace prjPadaria.Models
{
    public class Pedido
    {
        public Pedido(int id, int clienteId, int usuarioId, DateTime dataPedido, List<ItemPedido> itens)
        {
            Id = id;
            ClienteId = clienteId;
            UsuarioId = usuarioId;
            DataPedido = dataPedido;
            Itens = itens;
        }

        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int UsuarioId {  get; set; }
        
        public DateTime DataPedido { get; set; }

        public List<ItemPedido> Itens {  get; set; } = new List<ItemPedido>();


        public void AdicionarItem(Produto produto, int qtd)
        {


        }
        public void RemoverItem(int itemId)
        {

        }
        public double CalcularTotal()
        {
            foreach (var item in Itens)
            {
            
            }
            return 0;
        }
        public void FecharPedido() { }

    }

}
