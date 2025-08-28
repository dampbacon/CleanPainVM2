namespace CleanPainVM2.Infrastructure
{
    public interface ILogger { void Log(string message); }
    public interface IMapper { TDestination Map<TDestination>(object source); }
}