using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game
{
    internal class GameWithTimeLimit:Game
    {
        public int TimeLimit;

        public GameWithTimeLimit(string name,int maxNumPlayers, int timeLimit):base(name,maxNumPlayers)
        {
            TimeLimit = timeLimit;
        }

        public override string ToString()
        {
            return base.ToString()+$"\n Time Limit for {Name} is {TimeLimit} minutes";
        }
    }
}
