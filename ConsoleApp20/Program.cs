
namespace ConsoleApp20
{
    static class MyExtensions
    {
        public static bool IsPalindrome(this string data)
        {
            if (string.IsNullOrEmpty(data)) return false;

            string clear = data.Replace(" ", "").ToLower();
            char[] arr = clear.ToCharArray();
            Array.Reverse(arr);

            return clear == new string(arr);
        }
        public static string Encrypt(this string data, int key)
        {
            if (string.IsNullOrEmpty(data)) return data;

            char[] result = new char[data.Length];

            for (int i = 0; i < data.Length; i++)
            {
                result[i] = (char)(data[i] + key);
            }

            return new string(result);
        }

        public static int CountSameElements(this Array arr, object value)
        {
            int count = 0;

            foreach (var item in arr)
            {
                if (item.Equals(value))
                    count++;
            }

            return count;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Task 1:");
            string str1 = "Level";
            Console.WriteLine(str1.IsPalindrome());
            Console.WriteLine("Task 2");
            string word = "Hello";
            Console.WriteLine(word.Encrypt(3));
            Console.WriteLine("Task 3");    
            int[] numbers = { 1, 2, 3, 2, 4, 2, 5 };
            Console.WriteLine(numbers.CountSameElements(2));
        }
    }
}

