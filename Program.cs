// You can apply some operations to this string where, in one operation,
// you can remove any occurrence of one of the substrings "AB" or "CD" from string.
// Return the minimum possible length of the resulting string that you can obtain.

string input = "ABFCACDB";

if (input.Contains("AB") || input.Contains("CD"))
{
    MinimumPossibleLength(input);
}
else
{
    Console.WriteLine($"Input length is {input.Length} characters long.");
}

static void MinimumPossibleLength(string methodInput)
{
    while (methodInput.Contains("AB") || methodInput.Contains("CD"))
    {
        //methodInput = methodInput.Replace("AB", string.Empty).Replace("CD", string.Empty);

        for (int i = 0; i < methodInput.Length - 1; i++)
        {
            if (methodInput[i] == 'A' && methodInput[i + 1] == 'B')
            {
                methodInput = methodInput.Remove(i, 2);
                break;
            }
            else if (methodInput[i] == 'C' && methodInput[i + 1] == 'D')
            {
                methodInput = methodInput.Remove(i, 2);
                break;
            }
        }
    }
    Console.WriteLine($"Minimum possible input length is {methodInput.Length} characters long.");
}