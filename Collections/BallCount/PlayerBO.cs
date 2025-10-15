using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BallCount
{
    internal class PlayerBO
    {
        List<int> overs = new List<int>();

        public void AddOversDetails(int oversBowled)
        {
            overs.Add(oversBowled);
        }

        public int GetNoOfBallaBowled()
        {
            int total = 0;
            foreach(int over in overs)
            {
                total += over;
            }
            return total*6;
        }
    }
}
