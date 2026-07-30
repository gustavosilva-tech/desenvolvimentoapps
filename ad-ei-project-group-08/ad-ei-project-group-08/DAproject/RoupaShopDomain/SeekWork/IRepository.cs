using RoupaShopDomain.SeekWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoupaShopDomain.SeekWork
{
    public interface IRepositorio<T> where T : Entity
    {

        void Create(T entity);
        void Update(T entity);
        void Delete(T entity);
        T FindbyId(int id);
        void Save();


        List<T> FindAll();


    }
}
