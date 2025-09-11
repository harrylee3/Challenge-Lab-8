// You can apply some operations to this string where, in one operation,
// you can remove any occurrence of one of the substrings "AB" or "CD" from string.
// Return the minimum possible length of the resulting string that you can obtain.

string input = "ABFCACDB";

MinimumPossibleLength(input);

static void MinimumPossibleLength(string methodInput)
{
    int previousLength = methodInput.Length;
    do
    {
        previousLength = methodInput.Length;
        methodInput = methodInput.Replace("AB", string.Empty).Replace("CD", string.Empty);
    }
    while (methodInput.Length != previousLength);
    

    /*
    for (int i = 0; i < methodInput.Length - 1; i++)
    {
        if (methodInput[i] == 'A' && methodInput[i + 1] == 'B')
        {
            methodInput = methodInput.Remove(i, 2);
            i = 0;
        }
        else if (methodInput[i] == 'C' && methodInput[i + 1] == 'D')
        {
            methodInput = methodInput.Remove(i, 2);
            i = 0;
        }
    }
    */
    Console.WriteLine($"Minimum possible input length is {methodInput.Length} characters long.");
}