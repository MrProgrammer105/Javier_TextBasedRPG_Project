using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;

namespace Javier_TextBasedRPG_Project
{
    class TextMain
    {
        static void Main(string[] args) 
        {
            
            //this is a while loop
            while (true)
            {
                //THe main menu screen
                Console.WriteLine(" ------------------------------------------");
                Console.WriteLine("|Welcome to Javier Text Based             |\n|               Role Playing Game         |");
                Console.WriteLine("|Please press the enter key to get started|");
                Console.WriteLine(" ------------------------------------------");

                ConsoleKeyInfo keyInfo = Console.ReadKey();
                if (keyInfo.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine("Welcome");
                    Character.CharacterSelection();
                    break;
                }

            }
            
        }
    }

    static class Character
    {
    
        public static void CharacterSelection()
        {
            bool programrun = true;
            while (programrun)
            {
                Console.WriteLine("Hello traveler welcome to my tavern please tell me about yourself? ");
                Console.WriteLine("Please select 1-4 to choose your class!!!");
                string[] CharactersInput = { "Knight", "Archer", "Sorcerer", "Bard" };
                for (int i = 0; i < CharactersInput.Length; i++)
                {
                    Console.WriteLine($"{i + 1} {CharactersInput[i]}");
                }
                string CharacterInput = Console.ReadLine();
                string CharacterSelection = "";

                //This will be the character selection Process
                if(int.TryParse(CharacterInput, out int result))
                {
                    switch (result) 
                    {
                        case 1:
                            Console.WriteLine("(The Knight) \nPROS!!! Strong with attacks and great armor protections \ncharming and charismatic \nWEAKNESS!!! Vulnerable to Magic and Music");
                            Console.WriteLine("please type 1. Yes to confirm or 2. No to go back ");
                            
                            string Confirm = Console.ReadLine();

                            if(int.TryParse(Confirm, out int FinalResult))
                            {
                                if(FinalResult == 1)
                                {
                                    CharacterSelection = CharactersInput[0];
                                    Console.WriteLine("You have selected " + CharacterSelection);
                                    programrun = false;
                                    //Story.MainStory();
                                }
                                else if(FinalResult == 2)
                                {
                                    Console.WriteLine("");
                                }
                            }

                            break;
                        case 2:
                            Console.WriteLine("(The Archer) \nPROS!!! decent with attacks but is accurate \nsilent but deadly \nWEAKNESS!!! Vulnerable to Strong attack against enemys and has bad protection");
                            Console.WriteLine("please type 1. Yes to confirm or 2. No to go back ");

                             Confirm = Console.ReadLine();

                            if (int.TryParse(Confirm, out FinalResult))
                            {
                                if (FinalResult == 1)
                                {
                                    CharacterSelection = CharactersInput[1];
                                    Console.WriteLine("You have selected " + CharacterSelection);
                                    programrun = false;
                                }
                                else if (FinalResult == 2)
                                {
                                    Console.WriteLine("");
                                }
                            }
                            break;

                        case 3:
                            Console.WriteLine("(The Sorcerer) \nPROS!!! Strong with Magic attacks and decent armor protections \nSmart and charismatic \nWEAKNESS!!! Vulnerable to Knights and Fire");
                            Console.WriteLine("please type 1. Yes to confirm or 2. No to go back ");

                            Confirm = Console.ReadLine();

                            if (int.TryParse(Confirm, out FinalResult))
                            {
                                if (FinalResult == 1)
                                {
                                    CharacterSelection = CharactersInput[2];
                                    Console.WriteLine("You have selected " + CharacterSelection);
                                    programrun = false;
                                }
                                else if (FinalResult == 2)
                                {
                                    Console.WriteLine("");
                                }
                            }
                            break;

                        case 4:
                            Console.WriteLine("(The Bard) \nPROS!!! Strong with Music and great social support \nSocial and charming  \nWEAKNESS!!! Vulnerable to attacks, weak protection, weak attacks");
                            Console.WriteLine("please type 1. Yes to confirm or 2. No to go back ");

                            Confirm = Console.ReadLine();

                            if (int.TryParse(Confirm, out FinalResult))
                            {
                                if (FinalResult == 1)
                                {
                                    CharacterSelection = CharactersInput[3];
                                    Console.WriteLine("You have selected " + CharacterSelection);
                                    programrun = false;
                                }
                                else if (FinalResult == 2)
                                {
                                    Console.WriteLine("");
                                }
                            }
                            break;
                    }
                }
                //this whole bottom part was from a youtube tutorial i watch however I made some of my own things for the mulitple if else choice of A B X Y
                //the action part
                Unit player = new Unit(100, 20, 12, 100, "Player");//1.HP.100 2.attack. 3.wtf 4.armorPoints
                Unit enemy = new Unit(75, 10, 7, 75, "Enemy Mage");
                //this is for enemy attack
                Random random = new Random();

                while (!player.IsDead && !enemy.IsDead)
                {
                    Console.WriteLine(player.UnitName + " HP = " + player.Hp + ". " + enemy.UnitName + " HP = " + enemy.Hp);
                    Console.WriteLine("It is the " + CharacterSelection + "'s Turn! What will you do? ");
                    Console.WriteLine(" (a) Attack \n (b) Heal \n (x) Shield \n (y) Run Away");
                    string choice = Console.ReadLine();

                    if (choice == "a")
                    {
                        player.Attack(enemy);
                    }
                    else if (choice == "b")
                    {
                        player.Heal();
                    }
                    if (choice == "x")
                    {
                        player.Defend(enemy);
                    }
                    else if (choice == "y")
                    {
                        player.Run();
                        break;
                    }

                    //this will break the loop!
                    if (player.IsDead || enemy.IsDead) break;

                    Console.WriteLine(player.UnitName + " HP = " + player.Hp + ". " + enemy.UnitName + " HP = " + enemy.Hp);
                    Console.WriteLine("Enemy Turn!!!");

                    //this is for the enemy
                    int rand = random.Next(0, 2);
                    if (rand == 0)
                    {
                        enemy.Attack(player);
                    }
                    else
                    {
                        enemy.Heal();
                    }

                }
            }
        }
    }
    /*
     static class Story
     {
        
        public static void MainStory()
        {
            Unit player = new Unit(100, 20, 12, "Player");
            Unit enemy = new Unit(75, 10, 7, "Enemy Mage");
            Console.WriteLine($"{Characters[i]} "+"Turn! What will you do? ");
            string choice = Console.ReadLine();

            if(choice == "a")
            {
                player.Attack(enemy);
            }
        }
     }
    */

    //THis whole bottown will be our game logic, I did had to follow a tutorial to make this work!

    
}
