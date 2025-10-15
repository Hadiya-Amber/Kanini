using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game
{
    internal class Game
    {
        public string Name;
        public int MaxNumPlayers;

        public Game(string name, int maxNumPlayers)
        {
            Name = name;
            MaxNumPlayers = maxNumPlayers;
        }

        public override string ToString()
        {
            return $"Maximum number of players for {Name} is {MaxNumPlayers}";            

        }
    }
}
