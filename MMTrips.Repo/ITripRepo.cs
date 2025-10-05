using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MMTrips.Core;
using MMTrips.Model;

namespace MMTrips.Repo
{
    public interface ITripRepo
    {
        IEnumerable<Trip> GetAll();
        Trip GetTripById(int id);
        Trip Create(Trip trip);
        Trip Update(Trip trip);
        bool Delete(int id);
    }
}
