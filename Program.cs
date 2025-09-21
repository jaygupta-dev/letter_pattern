namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("JAYANENDRA GUPTA");
            Console.WriteLine("----------------");
            Console.WriteLine();


            for (int i = 0; i < 12; i++)
            {
                for (int j = 0; j < 16; j++)
                {
                    if(i ==0)
                    {
                        Console.Write(" *");
                    }
                    else if (i  > 0 && i < 7)
                    { 
                        if(j == 7)
                        {
                            Console.Write(" *");
                        }
                        else
                        {
                            Console.Write("  ");
                        }
                    }
                    else if (i  != 11 && i > 6)
                    { 
                        if(j == 7 || j==0)
                        {
                            Console.Write(" *");
                        }
                        else
                        {
                            Console.Write("  ");
                        }
                    }
                    else if (i  == 11)
                    { 
                        if(j  < 7 && j != 0)
                        {
                            Console.Write(" *");
                        }
                        else
                        {
                            Console.Write(" ");
                        }
                    }
                }
                Console.WriteLine();
            }

            Console.ReadLine();
        }
    }
}
