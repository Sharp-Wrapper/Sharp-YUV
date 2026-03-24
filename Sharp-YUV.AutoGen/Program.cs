
using System.Diagnostics;
using static Sharp_YUV.YUV;
namespace Sharp_YUV.AutoGen
{
    internal class Program
    {
        static unsafe void Main(string[] args)
        {
            int w = 1920;
            int h = 1080;

            var i420 = File.ReadAllBytes("i420.yuv");

            var argb = new byte[w * h * 4];
            var sp = Stopwatch.StartNew();
            fixed (byte* i = i420)
            fixed (byte* o = argb)
            {
                var y = i;
                var u = i + w * h;
                var v = u + h * w / 4;
                for (int j = 0; j < 100; j++)
                {
                    sp.Restart();
                    var error = I420ToARGB(i, w, u, w / 2, v, w / 2, o, w * 4, w, h);
                    Console.WriteLine($"{error}:take times：{sp.ElapsedMilliseconds}ms");
                }
                
              
            }
          File.WriteAllBytes("argb.raw", argb);

            Console.WriteLine("Hello, World!");
        }
    }
}
