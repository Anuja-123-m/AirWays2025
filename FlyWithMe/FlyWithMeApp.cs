using FlyWithMe.Model;
using FlyWithMe.Repository;
using FlyWithMe.Service;
using FlyWithMe.Utility;
using FlyWithMe.ViewModel;

namespace FlyWithMe
{
    internal class FlyWithMeApp
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("------LOGIN------");
            string username;
            string password;
            while (true)
            {
                Console.Write("Enter Username: ");
                username = Console.ReadLine();
                if (Utility.CustomValidation.IsValidUserName(username))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid Username. Please try again.");
                }
            }
            while (true)
            {
                Console.Write("Enter Password: ");
                password = Utility.CustomValidation.ReadPassword();
                if (Utility.CustomValidation.IsValidPassword(password))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid Password. Please try again.");
                }
            }
            IService service = new ServiceImpl(new RepositoryImpl());
            int cityId = await service.GetUserCity(username, password);
            if (cityId != 0)
            {
                Console.WriteLine($"Login successful");
                await ShowDashboard(cityId, service);
            }
            else
            {
                Console.WriteLine("Login failed! Invalid username or password.");
            }
        }
        private static async Task ShowDashboard(int cityId, IService service)
        {
            while (true) {
                Console.WriteLine($"Welcome to your dashboard! Your city ID is: {cityId}");
                Console.WriteLine("1. List all flights in current city");
                Console.WriteLine("2. Search flights by ID");
                Console.WriteLine("3. Add flight details");
                Console.WriteLine("4. Edit flight details");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option: ");
                int choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        await GetFlightDetails(service, cityId);
                        break;
                    case 2:
                        await GetFlightByNum(service);
                        break;
                    case 3:
                        await AddFlightDetails(service);
                        break;
                    case 4:
                        await EditFlightDetails(service);
                        break;
                    case 5:
                        Console.WriteLine("Exiting the application. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }
        private static async Task GetFlightDetails(IService service, int portId)
        {
            List<FlightDTO> flights=await service.GetFlightDetailsByCity(portId);
            foreach (var flight in flights)
            {
                Console.WriteLine($"Flight ID: {flight.FlightNumber}, Departure: {flight.DepTime}, Arrival: {flight.ArrTime}");
            }
        }
        private static async Task GetFlightByNum(IService service)
        {
            Console.Write("Enter Flight ID: ");
            int flightNum=Convert.ToInt32(Console.ReadLine());
            FlightDTO flight = await service.GetFlightDetailsById(flightNum);
            // Implementation for getting flight by ID
            Console.WriteLine($"Flight Number: {flight.FlightNumber}, Departure: {flight.DepTime}, Arrival: {flight.ArrTime}");
        }

        private static async Task AddFlightDetails(IService service)
        {
            Console.Write("Enter Flight Number: ");
            int flightNumber = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Departure Airport Id: ");
            int depCity = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Arrival Airport Id: ");
            int arrCity = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Departure Date (yyyy-MM-dd): ");
            DateTime depDate = DateTime.Parse(Console.ReadLine());
            Console.Write("Enter Departure Time (HH:mm): ");
            DateTime depTime = DateTime.ParseExact(Console.ReadLine(), "HH:mm", null);
            Console.Write("Enter Arrival Date (yyyy-MM-dd): ");
            DateTime arrDate = DateTime.Parse(Console.ReadLine());
            Console.Write("Enter Arrival Time (HH:mm): ");
            DateTime arrTime = DateTime.ParseExact(Console.ReadLine(), "HH:mm", null);

            var flight = new FlightDTO
            {
                FlightNumber = flightNumber,
                DepCity = depCity,
                ArrCity = arrCity,
                DepDate = depDate,
                DepTime = depDate.Date.Add(depTime.TimeOfDay),
                ArrDate = arrDate,
                ArrTime = arrDate.Date.Add(arrTime.TimeOfDay)
            };

            await service.AddFlight(flight);
            Console.WriteLine("Flight added successfully.");
        }

        private static async Task EditFlightDetails(IService service)
        {
            Console.Write("Enter Flight Number to update: ");
            int flightNumber = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter new Departure Airport Id: ");
            int depCity = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter new Arrival Airport Id: ");
            int arrCity = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter new Departure Date (yyyy-MM-dd): ");
            DateTime depDate = DateTime.Parse(Console.ReadLine());
            Console.Write("Enter new Departure Time (HH:mm): ");
            DateTime depTime = DateTime.ParseExact(Console.ReadLine(), "HH:mm", null);
            Console.Write("Enter new Arrival Date (yyyy-MM-dd): ");
            DateTime arrDate = DateTime.Parse(Console.ReadLine());
            Console.Write("Enter new Arrival Time (HH:mm): ");
            DateTime arrTime = DateTime.ParseExact(Console.ReadLine(), "HH:mm", null);

            var flight = new FlightDTO
            {
                FlightNumber = flightNumber,
                DepCity = depCity,
                ArrCity = arrCity,
                DepDate = depDate,
                DepTime = depDate.Date.Add(depTime.TimeOfDay),
                ArrDate = arrDate,
                ArrTime = arrDate.Date.Add(arrTime.TimeOfDay)
            };

            await service.UpdateFlight(flight);
            Console.WriteLine("Flight updated successfully.");
        }
    }
}
