using OnlineLearningPlatform.OnlinePlatformDbContext;

namespace OnlineLearningPlatform
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();
        }
    }
}
