using System;

public class MatchSummary
{
    public int Score;
    public int EnemiesKilled;
    public int TimePlayedInSeconds;
}

public class MatchPerformanceCalculator
{
    public float Calculate(MatchSummary summary)
    {
        return summary.Score / (float)(summary.TimePlayedInSeconds + 1);
    }
}

public class MatchSummaryFormatter
{
    private readonly MatchPerformanceCalculator calculator;

    public MatchSummaryFormatter(MatchPerformanceCalculator calculator)
    {
        this.calculator = calculator;
    }

    public string Format(MatchSummary summary)
    {
        return $"Score: {summary.Score} | Kills: {summary.EnemiesKilled} | Performance: {calculator.Calculate(summary)}";
    }
}

public interface IMatchExporter
{
    void Export(MatchSummary summary);
}

public class JSONExporter : IMatchExporter
{
    public void Export(MatchSummary summary)
    {
        Console.WriteLine("Exporting match summary to JSON...");
    }
}

public class XMLExporter : IMatchExporter
{
    public void Export(MatchSummary summary)
    {
        Console.WriteLine("Exporting match summary to XML...");
    }
}
