using System;
using System.Collections.Generic;
using System.IO.IsolatedStorage;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniGame_Lobby
{
    class Lobby
    {
        public void box()
        {
            int width = 50;   
            int height = 10;   

            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    if (i == 0 || i == height - 1 || j == 0 || j == width - 1)
                        Console.Write("=");
                    else
                        Console.Write(" ");
                }
                Console.WriteLine();
            }
        }
    }
}
