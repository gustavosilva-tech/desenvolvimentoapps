using RoupaShopDomain.SeekWork;
using System;
using System.Collections.Generic;
using System.Text;


namespace RoupaShopDomain.Models
{
    public class Favoritos : Entity
    {

        public int ProdutoId { get; set; }

        public int UserId { get; set; }

        public Produto Produto { get; set; }

        public Usuario User { get; set; }





        public override string ToString()
        {
            return base.ToString();

        }







    }
}
