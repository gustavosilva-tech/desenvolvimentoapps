using RoupaShopDomain.Models;
using RoupaShopDomain.SeekWork;
using System;
using System.Collections.Generic;
using System.Text;

namespace RoupaShopDomain.Repositorio
{
    public interface IprodutoRepositorio : IRepositorio<Produto>
    {

        Produto FindbyName(string name);


        Produto FindByIdProduto(int id);






    }
}
