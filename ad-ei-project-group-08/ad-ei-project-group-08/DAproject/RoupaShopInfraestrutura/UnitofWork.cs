using RoupaShopDomain;
using RoupaShopDomain.Repositorio;
using RoupaShopInfraestrutura.repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;


namespace RoupaShopInfraestrutura
{
    public class UnitOfWork : IUnitofWork
    {
        private RoupaShopDBcontext _RoupaShopDBcontext;


        public UnitOfWork()
        {
            _RoupaShopDBcontext = new RoupaShopDBcontext();
            _RoupaShopDBcontext.Database.EnsureCreated();
        }



        public IprodutoRepositorio ProdutoRepositorio => new ProdutoRepositorio(_RoupaShopDBcontext);

        public IFornecedorRepositorio FornecedorRepositorio => new FornecedorRepositorio(_RoupaShopDBcontext);

        public IfavoritosRepositorio FavoritosRepositorio => new FavoritosRepositorio(_RoupaShopDBcontext);

        public IUsuariorepositorio UsuarioRepositorio => new UsuarioRepositorio(_RoupaShopDBcontext);

        public IcategoriaRepositorio CategoriaRepositorio => new CategoriaRepositorio(_RoupaShopDBcontext);

        public IcarrinhoRepositorio CarrinhoRepositorio => new CarrinhoRepositorio(_RoupaShopDBcontext);




        public void Dispose()
        {
            _RoupaShopDBcontext.Dispose();
        }

        public void Save()
        {
            _RoupaShopDBcontext.SaveChanges();
        }
    }
}
