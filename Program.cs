namespace SwapValues
{
     

    public class Program
    {
        static void Main(string[] args)
        {
            int a = 2, b = 3;
            float i = 2.1f, j = 3.1f;
            SwapValues<int>(ref a, ref b);
        }
         

        public static void SwapValues<T>(ref T a, ref T b)
        {
            var temp = a;
            a = b;
            b = a;
        }
        
    }
}
