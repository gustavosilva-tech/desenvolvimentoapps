using RoupaShopDomain.SeekWork;
using System;
using System.Collections.Generic;
using System.Text;

namespace RoupaShopDomain.Models
{
    public class Usuario : Entity
    {
        public string Nome { get; set; }

        public string Password { get; set; }

        public string Mail { get; set; }


        public string Morada { get; set; }

        public string Contacto { get; set; }

        public string Localidade { get; set; }

        public string CodigoPostal { get; set; }

        public List<Favoritos> favoritos { get; set; }

        public List<Carrinho> carrinhodecompras { get; set; }


        public Usuario()
        {

            favoritos = new List<Favoritos>();
            carrinhodecompras = new List<Carrinho>();
        }

        public override string ToString()
        {
            return Nome;
        }

    }
}
