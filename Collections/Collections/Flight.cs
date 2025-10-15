using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections
{
    internal class Flight
    {
        static Dictionary<string, TimeSpan> flight = new Dictionary<string, TimeSpan>()
        {
            {"ZW346", new TimeSpan(12, 30, 0)},
            {"BR267", new TimeSpan(9, 0, 0)},
            {"AR456", new TimeSpan(18, 0, 0)}
        };

        public static string flightStatus(string flightNo)
        {
            TimeSpan departureTime = flight[flightNo];
            TimeSpan currentTime = DateTime.Now.TimeOfDay;

            if (currentTime > departureTime)
            {
                return "Flight already left";
            }
            return $"Time to flight : {(departureTime - currentTime).ToString(@"hh\:mm\:ss")}";

        }
    }
}
