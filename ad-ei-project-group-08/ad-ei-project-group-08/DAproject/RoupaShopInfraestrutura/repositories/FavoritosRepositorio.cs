using Microsoft.EntityFrameworkCore;
using RoupaShopDomain.Models;
using RoupaShopDomain.Repositorio;
using RoupaShopDomain.SeekWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace RoupaShopInfraestrutura.repositories
{
    public class FavoritosRepositorio : Repositorio<Favoritos>, IfavoritosRepositorio
    {

        public FavoritosRepositorio(RoupaShopDBcontext dbcontext) : base(dbcontext)
        {
        }

        public Favoritos FindbyFavoritosId(int id)
        {
            return _dbcontext.favoritos.SingleOrDefault(p => p.Id == id);
        }

        public List<Favoritos> FindAllByUserId(int userid)
        {

            return _dbcontext.favoritos.Where(u => u.UserId == userid).OrderBy(u => u.UserId).ToList();
        }



        public List<Favoritos> FindAllByProdutoId(int produtoid)
        {

            return _dbcontext.favoritos.Where(u => u.ProdutoId == produtoid).OrderBy(u => u.ProdutoId).ToList();
        }





        public override Favoritos FindOrCreate(Favoritos entity)
        {
            var p = FindbyId(entity.Id);
            if (p == null)
            {
                Create(entity);
                p = entity;

            }
            return p;
        }

    }
}
