using RoupaShopDomain.Repositorio;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace RoupaShopDomain
{
    public interface IUnitofWork : IDisposable
    {
        IcarrinhoRepositorio CarrinhoRepositorio { get; }
        IcategoriaRepositorio CategoriaRepositorio { get; }
        IfavoritosRepositorio FavoritosRepositorio { get; }
        IFornecedorRepositorio FornecedorRepositorio { get; }
        IprodutoRepositorio ProdutoRepositorio { get; }
        IUsuariorepositorio UsuarioRepositorio { get; }

    }
}


   