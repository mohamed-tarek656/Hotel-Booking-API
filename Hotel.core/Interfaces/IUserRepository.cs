using Hotel.core.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.core.Interfaces
{
    public interface IUserRepository:IGenericRepository<User>
    {
        // for future use if i want to add any specific method for user repository
    }
}
