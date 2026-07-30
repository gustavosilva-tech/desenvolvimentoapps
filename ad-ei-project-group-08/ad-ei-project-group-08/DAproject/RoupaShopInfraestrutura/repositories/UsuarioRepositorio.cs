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

    public class UsuarioRepositorio : Repositorio<Usuario>, IUsuariorepositorio
    {

        public UsuarioRepositorio(RoupaShopDBcontext dBcontext) : base(dBcontext)
        {

        }

        public List<Usuario> FindAllByNameStartWith(string n)
        {

            return _dbcontext.Users.Where(u => u.Nome.StartsWith(n))
               .OrderBy(u => u.Nome).ToList();
        }


        public Usuario FindbyName(string name)
        {

            return _dbcontext.Users.SingleOrDefault(p => p.Nome == name);

        }

        public Usuario Findbypass(string pass)
        {
            return _dbcontext.Users.SingleOrDefault(p => p.Password == pass);
        }



        public override Usuario FindOrCreate(Usuario entity)
        {
            var p = FindbyName(entity.Nome);
            if (p == null)
            {
                Create(entity);
                p = entity;

            }
            return p;
        }





    }

}
