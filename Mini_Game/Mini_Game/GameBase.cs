using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniGame_Framework
{
    class GameBase
    {
        protected string GameName { get; private set; } // 캡슐화

        public GameBase(string name)
        {
            GameName = name;
        }

        public virtual void Start()
        {
            Console.WriteLine("게임 시작!");
        }

        protected void ShowResult(string player, string computer)
        {
            if (player == computer)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("무승부!");
            }
            else if ((player == "가위" && computer == "보") ||
                     (player == "바위" && computer == "가위") ||
                     (player == "보" && computer == "바위"))
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("승리!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("패배!");
            }

            Console.ResetColor();
        }
    }
}
