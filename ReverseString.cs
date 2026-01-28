namespace CSharp_OOP_Basics
{
    public class ReverseString
    {
        public static string Reverse(string input)
        {
            char[] arr = input.ToCharArray();
            System.Array.Reverse(arr);
            return new string(arr);
        }
    }
}
