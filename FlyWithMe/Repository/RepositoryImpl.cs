using FlyWithMe.Model;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;
using FlyWithMe.ViewModel;
using ClassLibraryDatabaseConnection;

namespace FlyWithMe.Repository
{
    public class RepositoryImpl : IRepository
    {
        string winConnString = ConfigurationManager.ConnectionStrings["CsWinSql"].ConnectionString;

       
        public async Task<int> GetUserCity(string username, string password)
        {
            int cityId = 0;
            try
            {
                using (SqlConnection conn = ConnectionManager.OpenConnection(winConnString))
                {
                    SqlCommand command = new SqlCommand("sp_ReturnCityId", conn);
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserName", username);
                    command.Parameters.AddWithValue("@Password", password);

                    SqlParameter cityIdParameter = new SqlParameter("@CityId", System.Data.SqlDbType.Int)
                    {
                        Direction = System.Data.ParameterDirection.Output
                    };
                    command.Parameters.Add(cityIdParameter);

                    await command.ExecuteNonQueryAsync();

                    if (cityIdParameter.Value != DBNull.Value)
                        cityId = Convert.ToInt32(cityIdParameter.Value);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching city: {ex.Message}");
                throw;
            }
            return cityId;
        }

    
        public async Task<List<FlightDTO>> GetFlightDetails()
        {
            List<FlightDTO> flights = new List<FlightDTO>();
            try
            {
                using SqlConnection conn = ConnectionManager.OpenConnection(winConnString);
                SqlCommand command = new SqlCommand("sp_GetAllFlights", conn)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };

                using SqlDataReader reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    flights.Add(new FlightDTO
                    {
                        FlightNumber = Convert.ToInt32(reader["FlightNumber"]),
                        DepCity = Convert.ToInt32(reader["DepAirportId"]),
                        ArrCity = Convert.ToInt32(reader["ArrAirportId"]),
                        DepDate = Convert.ToDateTime(reader["DepDate"]),
                        DepTime = Convert.ToDateTime(reader["DepDate"]).Date.Add((TimeSpan)reader["DepTime"]),
                        ArrDate = Convert.ToDateTime(reader["ArrDate"]),
                        ArrTime = Convert.ToDateTime(reader["ArrDate"]).Date.Add((TimeSpan)reader["ArrTime"])
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching flights: {ex.Message}");
                throw;
            }
            return flights;
        }

       
        public async Task<List<FlightDTO>> GetFlightsById(int portId)
        {
            List<FlightDTO> matchingFlights = new List<FlightDTO>();
            try
            {
                List<FlightDTO> flights = await GetFlightDetails();
                foreach (var flight in flights)
                {
                    if (flight.DepCity == portId || flight.ArrCity == portId)
                        matchingFlights.Add(flight);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching flights by PortId {portId}: {ex.Message}");
                throw;
            }
            return matchingFlights;
        }

        
        public async Task<FlightDTO> GetFlightDetailsById(int flightNum)
        {
            try
            {
                List<FlightDTO> flights = await GetFlightDetails();
                foreach (var f in flights)
                {
                    if (f.FlightNumber == flightNum)
                        return f;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching flight {flightNum}: {ex.Message}");
                throw;
            }
            return null;
        }

       
        public async Task AddFlight(FlightDTO flight)
        {
            try
            {
                using SqlConnection conn = ConnectionManager.OpenConnection(winConnString);
                SqlCommand command = new SqlCommand("sp_AddFlight", conn)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@FlightNumber", flight.FlightNumber);
                command.Parameters.AddWithValue("@DepAirportId", flight.DepCity);
                command.Parameters.AddWithValue("@ArrAirportId", flight.ArrCity);
                command.Parameters.AddWithValue("@DepDate", flight.DepDate.Date);
                command.Parameters.AddWithValue("@DepTime", flight.DepTime.TimeOfDay);
                command.Parameters.AddWithValue("@ArrDate", flight.ArrDate.Date);
                command.Parameters.AddWithValue("@ArrTime", flight.ArrTime.TimeOfDay);

                await command.ExecuteNonQueryAsync();
                Console.WriteLine($"Flight {flight.FlightNumber} added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding flight: {ex.Message}");
                throw;
            }
        }

        
        public async Task UpdateFlight(FlightDTO flight)
        {
            try
            {
                using SqlConnection conn = ConnectionManager.OpenConnection(winConnString);
                using SqlCommand command = new SqlCommand("sp_UpdateFlight", conn)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@FlightNumber", flight.FlightNumber);
                command.Parameters.AddWithValue("@DepAirportId", flight.DepCity);
                command.Parameters.AddWithValue("@ArrAirportId", flight.ArrCity);
                command.Parameters.AddWithValue("@DepDate", flight.DepDate.Date);
                command.Parameters.AddWithValue("@DepTime", flight.DepTime.TimeOfDay);
                command.Parameters.AddWithValue("@ArrDate", flight.ArrDate.Date);
                command.Parameters.AddWithValue("@ArrTime", flight.ArrTime.TimeOfDay);

                int rowsAffected = await command.ExecuteNonQueryAsync();

                if (rowsAffected == 0)
                {
                    Console.WriteLine($" No flight found with FlightNumber = {flight.FlightNumber}. Update skipped.");
                }
                else
                {
                    Console.WriteLine($" Flight {flight.FlightNumber} updated successfully.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating flight: {ex.Message}");
                throw;
            }
        }
    }
}
