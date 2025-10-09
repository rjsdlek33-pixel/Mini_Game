using MiniGame_Lobby;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace RockPaperScissors
{
    class RockPaperScissorsGame
    {
        public void Start()
        {
            Console.Clear();
            Console.WriteLine("=== 가위 바위 보 게임 ===");

            string[] choices = { "가위", "바위", "보" };
            Random rand = new Random();

            while (true)
            {
                Console.Write("가위, 바위, 보 중 하나를 입력 (종료: exit): ");
                string player = Console.ReadLine();

                if (player.ToLower() == "exit")
                    break;

                if (!choices.Contains(player))
                {
                    Console.WriteLine("잘못된 입력입니다.");
                    continue;
                }

                string computer = choices[rand.Next(0, 3)];
                Console.WriteLine($"컴퓨터: {computer}");

                if (player == computer)
                    Console.WriteLine("무승부!");
                else if ((player == "가위" && computer == "보") ||
                         (player == "바위" && computer == "가위") ||
                         (player == "보" && computer == "바위"))
                    Console.WriteLine("승리!");
                else
                    Console.WriteLine("패배!");
            }

            Console.WriteLine("게임을 종료하고 로비로 돌아갑니다...");
            Console.ReadKey();
            Console.Clear();

            Lobby lobby = new Lobby();
            lobby.show(); 
        }
    }
}

