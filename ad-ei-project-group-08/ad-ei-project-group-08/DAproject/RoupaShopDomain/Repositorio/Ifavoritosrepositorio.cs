using RoupaShopDomain.SeekWork;
using RoupaShopDomain.Models;
using System;   
using System.Collections.Generic;
using System.Text;

namespace RoupaShopDomain.Repositorio
{
    public interface IfavoritosRepositorio : IRepositorio<Favoritos>
    {

        List<Favoritos> FindAllByProdutoId(int produtoId);

        List<Favoritos> FindAllByUserId(int userId);


        Favoritos FindbyFavoritosId(int id);


    }
}
