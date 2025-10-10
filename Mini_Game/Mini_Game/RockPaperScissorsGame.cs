using Mini_Game;
using MiniGame_Lobby;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniGame_Framework;


namespace RockPaperScissors
{
    class RockPaperScissorsGame : GameBase
    {
        private readonly string[] choices = { "가위", "바위", "보" }; // 캡슐화
        private readonly Random rand = new Random();

        public RockPaperScissorsGame() : base("가위 바위 보 게임") { }

        // Start() 오버라이드 → 다형성
        public override void Start()
        {
            Console.Clear();
            Console.WriteLine($"=== {GameName} ===");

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

                ShowResult(player, computer);
            }

            Console.WriteLine("게임을 종료하고 로비로 돌아갑니다...");
            Console.ReadKey();
            Console.Clear();

            Lobby lobby = new Lobby();
            lobby.Show();
        }
    }
}

