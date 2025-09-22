using FlyWithMe.Model;
using FlyWithMe.Repository;
using FlyWithMe.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlyWithMe.Service
{
    public class ServiceImpl : IService
    {
        private readonly IRepository _repository;
        public ServiceImpl(IRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<FlightDTO>> GetFlightDetails()
        {
            return await _repository.GetFlightDetails();
        }

        public async Task<List<FlightDTO>> GetFlightDetailsByCity(int portId)
        {
            return await _repository.GetFlightsById(portId);
        }

        public async Task<FlightDTO> GetFlightDetailsById(int flightNum)
        {
            return await _repository.GetFlightDetailsById(flightNum);
        }

        public async Task<int> GetUserCity(string username, string password)
        {
            return await _repository.GetUserCity(username,password);
        }

        public async Task AddFlight(FlightDTO flight)
        {
            await _repository.AddFlight(flight);
        }

        public async Task UpdateFlight(FlightDTO flight)
        {
            await _repository.UpdateFlight(flight);
        }
    }
}
