using RoupaShopDomain.SeekWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoupaShopDomain.Models
{

    public class Fornecedor : Entity
    {

        public string nomedamarca { get; set; }

        public string email { get; set; }

        public string contacto { get; set; }

        public int ProdutoId { get; set; }

        public List<Produto> Produtos { get; set; }

        public Fornecedor()
        {
            Produtos = new List<Produto>();

        }


        public Fornecedor(string no, string mail, string cont, int pri)
        {

            nomedamarca = no;
            email = mail;
            contacto = cont;
            ProdutoId = pri;
            Produtos = new List<Produto>();


        }

        public override string ToString()
        {
            return nomedamarca;

        }

    }

}
