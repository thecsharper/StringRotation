Console.WriteLine(Solution.CanRotateTo("abcde", "cdeab"));   // True
Console.WriteLine(Solution.CanRotateTo("abcde", "eabcd"));   // True
Console.WriteLine(Solution.CanRotateTo("abc", "acb"));       // False
Console.WriteLine(Solution.CanRotateTo("hello", "lohel"));   // True
Console.WriteLine(Solution.CanRotateTo("", ""));             // True
Console.WriteLine(Solution.CanRotateTo("a", "a"));           // True
Console.WriteLine(Solution.CanRotateTo("ab", "ba"));         // True

public class Solution
{
    public static bool CanRotateTo(string a, string b)
    {
        // Must be same length, otherwise impossible
        if (a.Length != b.Length) return false;

        // Edge case: empty strings
        if (a.Length == 0) return true;

        string doubled = a + a;           // O(n)
        return doubled.Contains(b);       // O(n) in .NET (efficient implementation)
    }
}