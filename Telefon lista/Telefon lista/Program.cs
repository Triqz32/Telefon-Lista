using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Telefon_lista
{
    internal class Program
    {
        static void Print(string text)
        {
            foreach (char letter in text)
            {
                Console.Write(letter);
                System.Threading.Thread.Sleep(5);
            }
            Console.Write('\n');
        }
        static void Print(string text, int pause)
        {
            foreach (char letter in text)
            {
                Console.Write(letter);
                System.Threading.Thread.Sleep(pause);
            }
            Console.Write('\n');// här och uppåt är text speeden ändra all console.writelines till Print för det ska funka.
        }
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            List<int> telefonnummer = new List<int>{ 12312412, 124124124, 354124125, 214124123, 53252352, 75544 };
            List<string> telefonname = new List<string> { "Sigma ", "ligma ", "fanum ", "rizz ", "loser ", "monkey " };

            while (true) {
                Print("om du vill se namnet på telfonlistan skriv 1");
                Print("Om du vill se hela telefon listan med nummern tryck 2");
                Print("om du vill lägga till ett nytt telefonnummer och namn tryck 3");
                Print("om du vill ta bort ett nummer tryck 4");
                string answer = Console.ReadLine().ToLower();
                if (answer == "1")// lägger 2 nya sidor på svaret aka du väljer vem eller du ser alla pådirekt
                {


                    Print("Hej, det hära är din telefonlista");
                    Print("Skriv bara namnet du ser undan för att det ska funka tack");
                    Print("vems telefonnummer vill du ha?");

                    for (int i = 0; i < telefonnummer.Count; i++)
                    {
                        
                        Print(telefonname[i]);//Säger alla telefonnamn
                    }

                    string input = Console.ReadLine();
                    for (int i = 0; i < telefonnummer.Count; i++)// när man skriver någons namn så ger den telefonnummern
                    {
                        //Print(telefonname[i]);

                        if (telefonname[i].ToLower().Contains(input.ToLower()))
                        {
                           
                            Print("Undan kan du se namnet och telefonnummret");
                            Print(telefonname[i]);
                            Print(telefonnummer[i].ToString());
                            Print("Vill du fortsätta och hitta ett annat nummer.");
                            Print("Skriv ja för att fortsätta.");
                            


                        }
                    }
                    
                }
                if (answer == "2")//svar 2 säger namn och nummer med mellanrum
                {
                    for (int i = 0; i < telefonnummer.Count; i++)
                    {
                        Print(telefonname[i] + " " + telefonnummer[i]);
                    }

                }
                if (answer == "3")
                {
                    Print("är du säker du vill lägga till ett ny nummer");//hur man ska med ett ny nummer och namn
                    Print("skriv Lägg till för att fortsätta");
                    answer = Console.ReadLine().ToLower();
                    if (answer == "lägg till")
                    {
                        Print("skriv namnet på den nya personen");
                        telefonname.Add(Console.ReadLine().ToLower());
                        Print("skriv deras telefonnumer");
                        telefonnummer.Add(int.Parse(Console.ReadLine()));
                        Print("De har blivit tilllägd!");
                    }
                }
                if (answer == "4")
                {
                    Print("skriv Ja för att börja ta bort");// hur man ska tabort något man har lagt till
                    answer = Console.ReadLine().ToLower();
                    if(answer == "ja")
                    {
                        Print("Skriv nummer på platsen du vill ta bort");
                        int input = int.Parse(Console.ReadLine());
                        telefonname.RemoveAt(input);
                        telefonnummer.RemoveAt(input);
                        
                    }
                }

                Print("Come back any day idk man just leave me be");//hihi haha
                Console.ReadKey();// när man trycker en knappt så går allt bort.
                Console.Clear();
                






            }



        }
    }
}
