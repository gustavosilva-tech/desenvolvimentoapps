using RoupaShopDomain.Models;
using RoupaShopDomain.SeekWork;
using System;
using System.Collections.Generic;
using System.Text;


namespace RoupaShopDomain.Repositorio
{
    public interface IcategoriaRepositorio : IRepositorio<Categoria>
    {

        Categoria FindbyName(string nome);




    }
}
