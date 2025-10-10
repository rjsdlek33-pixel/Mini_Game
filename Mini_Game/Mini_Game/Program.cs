using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniGame_Lobby;
using MiniGame_Framework; 

namespace Mini_Game
{
    class Program
    {
        static void Main(string[] args)
        {
            MiniGame_Lobby.Lobby lobby = new MiniGame_Lobby.Lobby();
            lobby.Box(); 
            lobby.Show();
        }
    }
}
