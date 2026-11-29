namespace BigPrimes;

internal class Program
{
    //prime number blow 2G-1
    static bool IsPrime(long number)
    {
        if (number <= 1) return false;
        if (number <= 3) return true;
        if (number % 2 == 0 || number % 3 == 0) return false;
        for (long i = 5; i * i <= number; i += 6)
        {
            if (number % i == 0 || number % (i + 2) == 0)
                return false;
        }

        return true;
    }
    static void Main(string[] args)
    {
        var filePath = "primes-binary.dat";
        int max = int.MaxValue;
        using var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.Read);
        //2G Prime Numbers
        var count = 0L;
        for (var i = 2; i<=max ; i = (i == 2 ? 3 : i + 2))
        {
            //把质数按照正数存储，其它按照负数存储
            //正负0都是正数，为节省空间，只存奇数，不存任何偶数
            //但第一个应该是1的地方，是2
            var j = IsPrime(i) ? i : -i;
            var bytes = BitConverter.GetBytes(j);
            stream.Write(bytes);
            if(bytes.Length != 4)
            {
                throw new Exception("bytes.Length != 4");
            }
            count +=bytes.Length;

            if (i % ushort.MaxValue == 0)
            {
                Console.WriteLine($"{count} bytes, {((100.0 * i) / max)}% done");
            }
        }
        Console.WriteLine($"Done, {count} bytes written to {filePath}");
    }
}
