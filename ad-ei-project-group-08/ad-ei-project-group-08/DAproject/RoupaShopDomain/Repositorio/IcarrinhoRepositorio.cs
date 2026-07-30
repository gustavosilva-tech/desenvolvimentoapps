using RoupaShopDomain.Models;
using RoupaShopDomain.SeekWork;
using System;
using System.Collections.Generic;
using System.Text;

namespace RoupaShopDomain.Repositorio
{
    public interface IcarrinhoRepositorio
           : IRepositorio<Carrinho>
    {

        Carrinho FindByCarrinhoId(int id);

        List<Carrinho> FindAllByUserId(int id);

        List<Carrinho> FindAllByProdutoId(int id);

    }
}
