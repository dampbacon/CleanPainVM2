using CleanPainVM2.Infrastructure;

namespace Program
{
    public class ConsoleLogger : CleanPainVM2.Infrastructure.ILogger { public void Log(string message) => Console.WriteLine($"[LOG] {message}"); }
    public class FakeMapper : IMapper { public TDestination Map<TDestination>(object source) => default!; }

}
