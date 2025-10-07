using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace GP_moving_player_Kevin
{
    internal class Program
    {
        static int x = 3;
        static int y = 3;
        static char direction = 'q';
        static bool gameover = false;
        static int SlowX = x;
        static int SlowY = y;
        static void Main(string[] args)
        {






            while (gameover == false)
            {
                SlowX = x;
                SlowY = y;
                PlayerDraw();
                
                PlayerUpdate();
                CleanUp();





            }

        }
        static void CleanUp()
        {
            Console.SetCursorPosition(SlowX,SlowY);
            Console.BackgroundColor = ConsoleColor.Cyan;
            Console.Write(" ");
            Console.BackgroundColor = ConsoleColor.Black;
        }
        static void PlayerDraw()
        {
            Console.SetCursorPosition(x, y);

            Console.Write("0");
        }

        static void PlayerUpdate()
        {




            bool workinginput = false;
            while (workinginput == false)
            {
                
                ConsoleKeyInfo input = Console.ReadKey();
                Console.SetCursorPosition(x+1, y);
                Console.Write(" ");
                ConsoleKey inputChar = input.Key;
                


                if (inputChar == ConsoleKey.Escape)
                {
                    gameover = true;
                }


                else if (inputChar == ConsoleKey.A)
                {
                    x--;
                    workinginput = true;
                }

                else if (inputChar == ConsoleKey.D)
                {
                    x++;
                    workinginput = true;
                }

                else if (inputChar == ConsoleKey.W)
                {
                    y--;
                    workinginput = true;
                }

                else if (inputChar == ConsoleKey.S)
                {
                    y++;
                    workinginput = true;
                }

                if (x < 3)
                {
                    x++;
                }

                if (y < 3)
                {
                    y++;
                }
                if (x > 13)
                {
                    x--;
                }

                if (y > 13)
                {
                    y--;
                }
            }
            
        }
    }
}
