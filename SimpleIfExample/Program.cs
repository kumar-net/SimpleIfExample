namespace SimpleIfExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            Syntax for simple if: //Here condition is True it will go into if condtion
 
            If (condition)                 //Here condition is True it will go into if condtion
            { 
            Statements;                   //Here condition is False it will go out of the if condtion */
            

                Console.WriteLine("enter a vaalue");    // Console.WriteLine is used to print the value in commmand prompt
                int a = int.Parse(Console.ReadLine());  //Console.ReadLine is used to read the text from command prompt by default it reads the data in string format
                Console.WriteLine("enter b value");     // So we need to parse the data to required format
                int b = int.Parse(Console.ReadLine());
                if (a > b)                               //Here condition is True it will go into if condtion
                {  //Open curly bracket
                    Console.WriteLine(" a is grater than b");

                }
                //Close curly bracket
                Console.ReadLine();

                //Note: If condition is true it executes the If block.Otherwise it will come out of the loop.
        }
    }
}
