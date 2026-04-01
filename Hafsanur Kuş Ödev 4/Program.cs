using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kelime_Bulma_Uygulamasi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd=new Random();
            char[] chars = {'A','B','C','D','E','F','G','H','I','J','K','L','M','N','O','P','Q','R','S','T','U','V','W','X','Y','Z'};
            char[,] chars2 = new char[10,10];
            Console.BackgroundColor= ConsoleColor.White;
            Console.ForegroundColor= ConsoleColor.DarkMagenta;
            for (int i = 0; i < 10; i++)
            {
                
               for (int j = 0; j < 10; j++)
                {
                    chars2[i,j] = chars[rnd.Next(10)];
                    Console.Write(chars2[i,j] + "  ");
                    
                }

                Console.WriteLine("");
            }
            Console.BackgroundColor= ConsoleColor.Black;

            Console.Write("Buldurmak istediğiniz kelimeyi girin: ");
            string kelime= Console.ReadLine();

            int ilkSatir = 0,ilkSutun = 0;
            bool bulundu = false;
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (chars2[i, j] == kelime[0])
                    {
                        bool eslesme = true;
                        for (int k = 0; k < kelime.Length; k++)
                        {
                            if (chars2[i, j + k] != kelime[k])
                            {
                                eslesme = false;
                                break;
                            }
                        }
                        if (eslesme)
                        {
                            Console.WriteLine($"Kelime bulundu (Soldan Sağa): Satır {i + 1}, Sütun {j + 1}");
                            bulundu = true;
                            break;
                        }
                    }
                }
            }
                for (int j = 0; j < 10 && !bulundu; j++)
                {
                    for (int i = 0; i <= 10 - kelime.Length; i++)
                    {
                        bool eslesme = true;

                        for (int k = 0; k < kelime.Length; k++)
                        {
                            if (chars2[i + k, j] != kelime[k])
                            {
                                eslesme = false;
                                break;
                            }
                        }

                        if (eslesme)
                        {
                            Console.WriteLine($"Kelime bulundu (Yukarıdan Aşağı): Satır {i + 1}, Sütun {j + 1}");
                            bulundu = true;
                            break;
                        }
                    }
                }

                
                if (!bulundu)
                {
                    Console.WriteLine("Kelime bulunamadı.");
                }
            

            Console.ReadLine();
        }
    }
}
