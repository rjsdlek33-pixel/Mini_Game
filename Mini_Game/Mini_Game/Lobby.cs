using MiniGame_Framework;
using RockPaperScissors;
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
        private Dictionary<string, GameBase> games;

        public Lobby()
        {
            // 게임 번호와 게임 객체 매핑 (다형성)
            games = new Dictionary<string, GameBase>()
            {
                { "1", new RockPaperScissorsGame() }
                // 나중에 다른 게임 추가 가능
            };
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Box();

                Console.Write("번호 선택: ");
                string choice = Console.ReadLine();

                if (choice == "2")
                {
                    Console.WriteLine("게임을 종료합니다.");
                    break;
                }
                else if (games.ContainsKey(choice))
                {
                    games[choice].Start(); // 다형성 활용
                }
                else
                {
                    Console.WriteLine("잘못된 입력입니다. 잠시 후 메뉴로 돌아갑니다...");
                    System.Threading.Thread.Sleep(1000);
                }
            }
        }

        public void Box()
        {
            int width = 50;
            int height = 10;

            string startText = "1. 게임 시작";
            string exitText = "2. 게임 종료";

            int startTextRow = height / 3;
            int startTextCol = (width - startText.Length) / 2;
            int exitTextRow = (height * 2) / 3;
            int exitTextCol = (width - exitText.Length) / 2;

            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    if (i == startTextRow && j >= startTextCol && j < startTextCol + startText.Length)
                    {
                        Console.Write(startText);
                        j = startTextCol + startText.Length - 1;
                        continue;
                    }

                    if (i == exitTextRow && j >= exitTextCol && j < exitTextCol + exitText.Length)
                    {
                        Console.Write(exitText);
                        j = exitTextCol + exitText.Length - 1;
                        continue;
                    }

                    if (i == 0 || i == height - 1 || j == 0 || j == width - 1)
                    {
                        Console.Write("=");
                    }

                    else
                    {
                        Console.Write(" ");
                    }
                }
                Console.WriteLine();
            }
        }
    }
}

