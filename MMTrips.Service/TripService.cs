using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MMTrips.Core;
using MMTrips.Model;
using MMTrips.Repo;

namespace MMTrips.Service
{
    public class TripService : ITripService
    {
        private readonly ITripRepo _TripRepo;

        public TripService(ITripRepo tripRepo)
        {
            _TripRepo = tripRepo;
        }

        public TripViewModel Create(TripViewModel trip)
        {
            Trip t = new Trip
            {
                Name = trip.Name,
                City = trip.City
            };

            _TripRepo.Create(t);

            return trip;
        }

        public bool Delete(int id)
        {
            Trip trip = _TripRepo.GetTripById(id);

            if(trip == null)
            {
                return false;
            }

            _TripRepo.Delete(id);

            return true;
        }

        public IEnumerable<TripViewModel> GetAll()
        {
            IEnumerable<Trip> trip = _TripRepo.GetAll();

            var result = trip.Select(t => new TripViewModel
            {
                Id = t.Id,
                Name = t.Name,
                City = t.City
            });
            return result;
        }

        public TripViewModel GetTripById(int id)
        {
            Trip t = _TripRepo.GetTripById(id);

            var result = new TripViewModel
            {
                Id = t.Id,
                Name = t.Name,
                City = t.City
            };

            return result;
        }

        public TripViewModel Update(TripViewModel trip)
        {
            Trip t = new Trip
            {
                Name = trip.Name,
                City = trip.City
            };

            _TripRepo.Update(t);

            return trip;
        }
    }
}
