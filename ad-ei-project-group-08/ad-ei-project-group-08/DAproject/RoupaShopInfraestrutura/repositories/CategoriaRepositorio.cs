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

    public class CategoriaRepositorio : Repositorio<Categoria>, IcategoriaRepositorio
    {

        public CategoriaRepositorio(RoupaShopDBcontext dBcontext) : base(dBcontext)
        {
        }

        public Categoria FindbyName(string name)
        {

            return _dbcontext.Categorias.SingleOrDefault(p => p.tipo == name);
        }


        public Categoria FindbyProdutoId(int id)
        {
            return _dbcontext.Categorias.SingleOrDefault(p => p.ProdutoId == id);
        }


        public override Categoria FindOrCreate(Categoria entity)
        {
            var p = FindbyName(entity.tipo);
            if (p == null)
            {
                Create(entity);
                p = entity;

            }
            return p;
        }

    }


}
