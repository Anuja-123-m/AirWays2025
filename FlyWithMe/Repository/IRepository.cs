using FlyWithMe.Model;
using FlyWithMe.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlyWithMe.Repository
{
    public interface IRepository
    {
        Task<int> GetUserCity(string username, string password);
        Task<List<FlightDTO>> GetFlightDetails();
        Task <List<FlightDTO>> GetFlightsById(int portId);
        Task<FlightDTO> GetFlightDetailsById(int flightNum);
        Task AddFlight(FlightDTO flight);
        Task UpdateFlight(FlightDTO flight);
    }
}
