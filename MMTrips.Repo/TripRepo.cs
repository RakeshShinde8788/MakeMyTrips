using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MMTrips.Core;

namespace MMTrips.Repo
{
    public class TripRepo : ITripRepo
    {
        private readonly TripDBContext _context;

        public TripRepo(TripDBContext context)
        {
            _context = context;
        }

        public Trip Create(Trip trip)
        {
            _context.Trips.Add(trip);
            _context.SaveChanges();
            return trip;
        }

        public bool Delete(int id)
        {
           var result = _context.Trips.Find(id);
            _context.Trips.Remove(result);
            _context.SaveChanges();

            return true;

        }


        public IEnumerable<Trip> GetAll()
        {
            return _context.Trips.ToList();

        }

        public Trip GetTripById(int id)
        {
            Trip t = _context.Trips.FirstOrDefault(t => t.Id == id);
            return t;
        }

        public Trip Update(Trip trip)
        {
            _context.Trips.Update(trip);
            _context.SaveChanges();

            return trip;
        }
    }
}
