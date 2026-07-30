using Microsoft.EntityFrameworkCore;
using RoupaShopDomain.Models;
using RoupaShopDomain.Repositorio;
using RoupaShopDomain.SeekWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace RoupaShopInfraestrutura.repositories
{
    public class CarrinhoRepositorio : Repositorio<Carrinho>, IcarrinhoRepositorio
    {

        public CarrinhoRepositorio(RoupaShopDBcontext dBcontext) : base(dBcontext)
        {
        }

        public Carrinho FindByCarrinhoId(int id)
        {
            return _dbcontext.Carrinhos.SingleOrDefault(p => p.Id == id);

        }

        public List<Carrinho> FindAllByUserId(int userid)
        {
            return _dbcontext.Carrinhos.Where(u => u.UserId == userid).OrderBy(u => u.UserId).ToList();

        }

        public List<Carrinho> FindAllByProdutoId(int produtoid)
        {
            return _dbcontext.Carrinhos.Where(r => r.ProdutoId == produtoid).OrderBy(r => r.ProdutoId).ToList();

        }

        public override Carrinho FindOrCreate(Carrinho entity)
        {
            var p = FindByCarrinhoId(entity.Id);
            if (p == null)
            {
                Create(entity);
                p = entity;

            }
            return p;
        }


    }
}
