using System;
using System.Collections.Generic;
using System.IO.IsolatedStorage;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RockPaperScissors;

namespace MiniGame_Lobby
{
    //10월 4일 box() 완료 
    class Lobby
    {
        public void show()
        {
            Console.Clear();
            box();

            Console.Write("번호 선택: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    RockPaperScissorsGame game = new RockPaperScissorsGame();
                    game.Start();
                    break;
                case "2":
                    Console.WriteLine("게임을 종료합니다.");
                    break;
                default:
                    Console.WriteLine("잘못된 입력입니다.");
                    Console.WriteLine("잠시 후 메뉴로 돌아갑니다...");
                    System.Threading.Thread.Sleep(1000);
                    show();
                    break;
            }
        }





        public void box()
        {
            int width = 50;
            int height = 10;

            string startText = "1. 게임 시작";
            string exitText = "2. 게임 종료";

            //게임 시작 위치
            int startTextRow = height / 3; 
            int startTextCol = (width - startText.Length) / 2;

            //게임 종료 위치
            int exitTextRow = (height * 2) / 3; // 대략 높이의 2/3 지점
            int exitTextCol = (width - exitText.Length) / 2; // 중앙 정렬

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

                    // 2. "게임 종료" 텍스트 출력 로직 (차순위)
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

