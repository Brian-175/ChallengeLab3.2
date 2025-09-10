
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Input string:");
        string? s = Console.ReadLine();
        StringSearch stringSearch = new StringSearch();
        int sum = stringSearch.DigitSum(s);
        Console.WriteLine($"Sum of digits: {sum}");
    }
}

public class StringSearch
{
    public int DigitSum(string s) 
    {
        
        int sum = 0;
        foreach (char c in s)
        {
            int num = 0;
            if (char.IsDigit(c))
            {
                num = c - '0';
            }
            else
            {
                num = 0;
            }
            sum += num;
                        
        }
        return sum;
    } 
}
