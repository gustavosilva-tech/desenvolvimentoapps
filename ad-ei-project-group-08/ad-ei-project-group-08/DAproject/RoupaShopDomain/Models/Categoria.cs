using RoupaShopDomain.SeekWork;
using System;
using System.Collections.Generic;
using System.Text;

namespace RoupaShopDomain.Models
{
    public class Categoria : Entity
    {

        public string tipo { get; set; }

        public int ProdutoId { get; set; }
        public List<Produto> Produtos { get; set; }

        public Categoria()
        {

            Produtos = new List<Produto>();

        }

        public Categoria(string t, int pri)
        {

            tipo = t;
            ProdutoId = pri;
            Produtos = new List<Produto>();


        }

        public override string ToString()
        {
            return base.ToString();
        }


    }
}
