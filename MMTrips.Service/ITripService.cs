using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MMTrips.Core;
using MMTrips.Model;

namespace MMTrips.Service
{
    public interface ITripService
    {
        IEnumerable<TripViewModel> GetAll();
        TripViewModel GetTripById(int id);
        TripViewModel Create(TripViewModel trip);
        TripViewModel Update(TripViewModel trip);
        bool Delete(int id);
    }
}
