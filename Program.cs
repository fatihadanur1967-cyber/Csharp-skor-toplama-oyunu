using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO;

namespace SkorToplamaOyunu
{
    internal class Program
    {
        class esya
        {
            public int x;
            public int y;
            public char sembol;
        }

        static void Logla(string mesaj)
        {
            File.AppendAllText("game_log.txt", mesaj + "\n");
        }

        static void Main(string[] args)
        {
            File.WriteAllText("game_log.txt", "----YENI OYUN BASLADI----\n");

            bool calısıyor = true;
            int skor = 0;
            int oyuncuX = 15;
            int oyuncuY = 20;
            int hedefSkor = 150;

            List<esya> esyalar = new List<esya>();
            Random rastgele = new Random();
            int sayac = 0;

            Console.CursorVisible = false;
            Console.Clear();

            while (calısıyor)
            {
                sayac++;

                Console.SetCursorPosition(0, 0);
                Console.Write("SKOR: " + skor + "   ");

                Console.SetCursorPosition(oyuncuX, oyuncuY);
                Console.Write(" ");

                int eskiX = oyuncuX;

                while (Console.KeyAvailable)
                {
                    ConsoleKey tus = Console.ReadKey(true).Key;
                    if (tus == ConsoleKey.LeftArrow && oyuncuX > 0)
                    {
                        oyuncuX--;
                    }
                    else if (tus == ConsoleKey.RightArrow && oyuncuX < Console.WindowWidth - 1)
                    {
                        oyuncuX++;
                    }

                    if (eskiX != oyuncuX)
                    {
                        Logla($"INPUT -> key={tus} playerX={oyuncuX} playerY={oyuncuY}");
                        eskiX = oyuncuX;
                    }
                }

                Console.SetCursorPosition(oyuncuX, oyuncuY);
                Console.Write("@");

                if (sayac % 30 == 0)
                {
                    esya yeniEsya = new esya();
                    yeniEsya.x = rastgele.Next(0, Console.WindowWidth - 1);
                    yeniEsya.y = 0;
                    yeniEsya.sembol = '*';

                    esyalar.Add(yeniEsya);

                    Logla($"UPDATE -> itemSpawned x={yeniEsya.x} y={yeniEsya.y}");
                }

                for (int i = 0; i < esyalar.Count; i++)
                {
                    Console.SetCursorPosition(esyalar[i].x, esyalar[i].y);
                    Console.Write(" ");

                    if (sayac % 5 == 0)
                    {
                        esyalar[i].y++;
                        Logla($"ITEM_MOVE -> itemX={esyalar[i].x} itemY={esyalar[i].y}");
                    }

                    if (esyalar[i].x == oyuncuX && esyalar[i].y == oyuncuY)
                    {
                        esyalar.RemoveAt(i);
                        skor += 10;
                        Logla($"COLLISION -> score={skor}");
                        i--;
                        continue;
                    }

                    if (esyalar[i].y >= Console.WindowHeight - 1)
                    {
                        esyalar.RemoveAt(i);
                        i--;
                    }
                    else
                    {
                        Console.SetCursorPosition(esyalar[i].x, esyalar[i].y);
                        Console.Write(esyalar[i].sembol);
                    }
                }


                if (skor >= hedefSkor)
                {
                    Logla($"GAME_OVER -> reason=TargetScoreReached finalScore={skor}");
                    calısıyor = false;
                }


                Thread.Sleep(10);

            }


            Console.Clear();
            Console.WriteLine("TEBRİKLER! OYUN BİTTİ.");
            Console.WriteLine("Toplam Skor: " + skor);
            Console.WriteLine("Oyun loglari 'game_log.txt' dosyasina kaydedildi.");
            Console.WriteLine("Kapatmak icin bir tusa basin");
            Console.ReadLine();
        }
    }
}