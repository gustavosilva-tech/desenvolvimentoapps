using RoupaShopDomain.Models;
using RoupaShopDomain.SeekWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoupaShopDomain.Repositorio
{
    public interface IFornecedorRepositorio : IRepositorio<Fornecedor>
    {

        Fornecedor FindbyName(string nome);

        Fornecedor FindbyId(int id);



    }
}
