using RoupaShopDomain.SeekWork;
using System;
using System.Collections.Generic;
using System.Text;

namespace RoupaShopDomain.Models
{
    public class Carrinho : Entity
    {



        public int Quantidade { get; set; }

        public float Total { get; set; }

        public int ProdutoId { get; set; }

        public int UserId { get; set; }

        public List<Produto> Produtos { get; set; }

        public Carrinho()
        {

            Produtos = new List<Produto>();

        }

        public Carrinho(int qua, float to, int pri, int usi)
        {


            Quantidade = qua;
            Total = to;
            ProdutoId = pri;
            UserId = usi;
            Produtos = new List<Produto>();
        }



    }

}
