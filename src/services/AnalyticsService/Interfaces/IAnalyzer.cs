using AnalyticsService.Models;

namespace AnalyticsService.Interfaces
{
    public interface IAnalyzer
    {
        object Analyze(List<Post> posts);
        object Analyze(List<Post> posts, int topN);
        object Analyze(IEnumerable<Post> posts);
    }
}
