using RoupaShopDomain.Models;
using RoupaShopDomain.SeekWork;
using System;
using System.Collections.Generic;
using System.Text;

namespace RoupaShopDomain.Repositorio
{
    public interface IUsuariorepositorio
           : IRepositorio<Usuario>
    {

        Usuario FindbyName(string name);

        List<Usuario> FindAllByNameStartWith(string n);

        Usuario Findbypass(string pass);



    }
}
