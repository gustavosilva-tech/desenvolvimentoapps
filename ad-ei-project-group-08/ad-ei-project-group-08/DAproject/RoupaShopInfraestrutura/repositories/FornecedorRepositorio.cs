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


    public class FornecedorRepositorio : Repositorio<Fornecedor>, IFornecedorRepositorio
    {

        public FornecedorRepositorio(RoupaShopDBcontext dBcontext) : base(dBcontext)
        {
        }

        public Fornecedor FindbyName(string name)
        {
            return _dbcontext.Fornecedores.SingleOrDefault(p => p.nomedamarca == name);
        }

        public Fornecedor FindbyIdFornecedor(int id)
        {
            return _dbcontext.Fornecedores.SingleOrDefault(p => p.Id == id);
        }

        public override Fornecedor FindOrCreate(Fornecedor entity)
        {
            var p = FindbyName(entity.nomedamarca);
            if (p == null)
            {
                Create(entity);
                p = entity;

            }
            return p;
        }



    }


}
