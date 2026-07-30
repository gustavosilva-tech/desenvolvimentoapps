using Microsoft.EntityFrameworkCore;
using RoupaShopDomain.Models;
using RoupaShopDomain.Repositorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoupaShopInfraestrutura.repositories
{


    public class ProdutoRepositorio : Repositorio<Produto>, IprodutoRepositorio
    {


        public ProdutoRepositorio(RoupaShopDBcontext dBcontext) : base(dBcontext)
        {
        }


        public Produto FindbyName(string name)
        {
            return _dbcontext.Produtos.SingleOrDefault(p => p.Nome == name);
        }

        public Produto FindByIdProduto(int id)
        {
            return _dbcontext.Produtos.SingleOrDefault(p => p.Id == id);
        }



        public override Produto FindOrCreate(Produto entity)
        {
            var p = FindbyName(entity.Nome);
            if (p == null)
            {
                Create(entity);
                p = entity;

            }
            return p;
        }



    }


}
