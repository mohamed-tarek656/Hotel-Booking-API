using Hotel.core.Entities.Products;
using Hotel.core.Interfaces;
using Hotel.Infratructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Infratructure.Repositories
{
    public class RoomRepository : GenericRepository<Room>, IRoomRepository
    {
        public RoomRepository(AppDbContext Context) : base(Context)
        {
        }
    }
}
