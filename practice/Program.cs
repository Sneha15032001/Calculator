using System;
namespace practice
{
    class Program
    {
        static void Main(String[] args)
        {
            Random random = new Random();
            bool playAgain = true;
            String Player;
            String Computer;
            String Answer;

            while (playAgain)
            {
                Player = "";
                Computer = "";
                Answer = "";

                while (Player != "ROCK" && Player != "PAPER" && Player != "SCISSORS" )
                {
                    Console.WriteLine("Enter ROCK,PAPER,or scissors: ");
                    Player = Console.ReadLine();
                    Player = Player.ToUpper();
                }
                
                switch(random.Next(1, 4))
                {
                    case 1:
                        Computer = "ROCK";
                        break;
                    case 2:
                        Computer = "PAPER";
                        break;
                    case 3:
                        Computer = "SCISSORS";
                        break;

                }
                Console.WriteLine("Player: " + Player);
                Console.WriteLine("Computer :" + Computer);

                switch(Player)
                {
                    case "ROCK":
                        if (Computer == "ROCK")
                        {
                            Console.WriteLine("Its a Draw!");
                        }
                        else if(Computer=="PAPER")
                        {
                            Console.WriteLine("we loose");
                        }
                        else
                        {
                            Console.WriteLine("You Win");
                        }
                        break;

                    case "PAPER":
                        if (Computer == "ROCK")
                        {
                            Console.WriteLine("You Win!");
                        }
                        else if (Computer == "PAPER")
                        {
                            Console.WriteLine("Its Draw");
                        }
                        else
                        {
                            Console.WriteLine("You loose");
                        }

                        break;

                    case "SCISSORS":
                        if (Computer == "ROCK")
                        {
                            Console.WriteLine("You loose!");
                        }
                        else if (Computer == "PAPER")
                        {
                            Console.WriteLine("you win");
                        }
                        else
                        {
                            Console.WriteLine("Its a Draw");
                        }
                        break;

                }

                Console.Write("Would you like to play again (N/Y): ");
                Answer = Console.ReadLine();
                Answer = Answer.ToUpper();
                {
                    if (Answer == "Y")
                    {
                        playAgain = true;
                    }
                    else
                    {
                        playAgain = false;
                    }
                }
                Console.WriteLine("thanks for playing ");
                Console.ReadKey();
            }



        }

    }


}

   