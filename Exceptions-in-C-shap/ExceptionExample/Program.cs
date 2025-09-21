using system;
class Program
{


    static void Main(string[] args)
    {
        try
        {
            BadMethod();
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Exception caught: " + ex.Messdoage);
        }
        Console.WriteLine("Program continues after exception handling.");
    }
    //bad method    
    public int BadMethod()
    {
        return 1 / 0;
    }

}