namespace BigPrimes;

internal class Program
{
    //prime number blow 2G-1:((1)*(even number:2) + (1G-1)*(odd numbers)) * 4(bytes/number)=4G
    static bool IsPrime(long number,List<long> primes)
    {
        if (number <= 1) return false;
        if (number <= 3) return true;
        if (number % 2 == 0 || number % 3 == 0) return false;
        //var isprime = true;
        //for(var i = 0;i<primes.Count;i++)
        //{
        //    if (number % primes[i] == 0)
        //    {
        //        isprime = false;
        //        break;
        //    }
        //}
        //return isprime;
        var alt_isprime = true;
        for (long i = 5; i * i <= number; i += 6)
        {
            if (number % i == 0 || number % (i + 2) == 0)
            {
                alt_isprime = false;
                break;
            }
        }
        //if(isprime != alt_isprime)
        //{
        //    throw new Exception($"isprime != alt_isprime, number={number}, isprime={isprime}, alt_isprime={alt_isprime}");
        //}
        return alt_isprime;
    }
    static void Main(string[] args)
    {
        var filePath = args.Length > 0 ? args[0] : "primes-binary.dat";
        long max = int.MaxValue;
        using var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.Read);
        //2G Prime Numbers
        var count = 0L;
        List<long> primes = [with(int.MaxValue/2)];
        //边界必须包含max，否则最后一个max可能是质数，没写入
        for (var i = 2L; i <= max; i = (i == 2 ? 3 : i + 2))
        {
            //把质数按照正数存储，其它按照负数存储
            //正负0都是正数，为节省空间，只存奇数，不存任何偶数
            //但第一个应该是1的地方，是2
            var j = IsPrime(i, primes) ? i : -i;
            var bytes = BitConverter.GetBytes(j);
            if (bytes.Length != sizeof(long))
            {
                throw new Exception($"bytes.Length != {sizeof(long)}");
            }
            if (j > 0)
            {
                primes.Add(j);
            }
            //只写入int的前4个字节，节省空间
            stream.Write(bytes, 0, sizeof(int));
            count += sizeof(int);
            if (i % ushort.MaxValue == 0)
            {
                Console.WriteLine($"{count} bytes, {((100.0 * i) / max)}% done");
            }
        }
        Console.WriteLine($"Done, {count} bytes written to {filePath}");
    }
}
