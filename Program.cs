using System;

public class FizzBuzzResult
{
    public string output = "";
    public int fizz;
    public int buzz;
    public int fizzBuzz;
}

public class FizzBuzzDetector
{
    static bool IsLetterOrDigit(char c)
    {
        int ascii = (int)c;

        return (ascii >= 48 && ascii <= 57) ||
            (ascii >= 65 && ascii <= 90) ||
            (ascii >= 97 && ascii <= 122);
    }

    static bool IsWordCharacter(char c)
    {
        return IsLetterOrDigit(c) || c == '\'';
    }
    public FizzBuzzResult getOverlappings(string input)
    {

        if (input == null)
            throw new ArgumentNullException(nameof(input));
        
        if (input.Length < 7 || input.Length > 100)
            throw new ArgumentException("Input length must be beetwen 7 and 100!");

        string output = "";
        int wordIndex = 0;
        int fizz = 0;
        int buzz = 0;
        int fizzBuzz = 0;

        int i = 0;

        while(i < input.Length)
        {
            if(IsWordCharacter(input[i]))
            {
                wordIndex++;

                bool isFizz = wordIndex % 3 == 0;
                bool isBuzz = wordIndex % 5 == 0;

                if(isFizz && isBuzz)
                {
                    output += "FizzBuzz";
                    fizzBuzz++;

                    while(i < input.Length && IsWordCharacter(input[i]))
                        i++;
                }
                else if (isFizz)
                {
                    output += "Fizz";
                    fizz++;

                    while(i < input.Length && IsWordCharacter(input[i]))
                        i++;
                }
                else if (isBuzz)
                {
                    output += "Buzz";
                    buzz++;

                    while(i < input.Length && IsWordCharacter(input[i]))
                        i++;
                }
                else
                {
                    while(i < input.Length && IsWordCharacter(input[i]))
                    {
                        output += input[i];
                        i++;
                    }
                }
            }
            else
            {
                output += input[i];
                i++;
            }
        }
        
        return new FizzBuzzResult
        {
            output = output,
            fizzBuzz = fizzBuzz,
            fizz = fizz,
            buzz = buzz
        };
    }
}

class Program
{
    static void Main(string[] args)
    {
        string text = "Mary had a little lamb Little lamb, little lamb Mary had a little lamb It's fleece was white as snow";

        FizzBuzzDetector detector = new FizzBuzzDetector();
        FizzBuzzResult result = detector.getOverlappings(text);

        Console.WriteLine("Output: ");
        Console.WriteLine(result.output);
        int count = result.fizz + result.buzz + result.fizzBuzz;
        Console.WriteLine("count: " + count);
        
        
    }
}
