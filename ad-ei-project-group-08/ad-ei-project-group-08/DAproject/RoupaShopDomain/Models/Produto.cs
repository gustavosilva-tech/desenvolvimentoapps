using RoupaShopDomain.SeekWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoupaShopDomain.Models
{
    public class Produto : Entity
    {
        public string Nome { get; set; }
        public string Marca { get; set; }
        public float Preco { get; set; }

        public List<Favoritos> favoritos { get; set; }




        public Produto()
        {
            favoritos = new List<Favoritos>();


        }

        public Produto(string nome, string marca, float pre)
        {
            Nome = nome;
            Marca = marca;
            Preco = pre;
            favoritos = new List<Favoritos>();


        }


        public override string ToString()
        {
            return Nome;
        }





    }

}

