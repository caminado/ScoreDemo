namespace ScoreDemo.Models;

public class ScoreDemoMinScores
{
    public int FirstPlaceMinScore { get; }
    public int SecondPlaceMinScore { get; }
    public int ThirdPlaceMinScore { get; }

    public ScoreDemoMinScores(int firstPlaceMinScore, int secondPlaceMinScore, int thirdPlaceMinScore)
    {
        FirstPlaceMinScore = firstPlaceMinScore;
        SecondPlaceMinScore = secondPlaceMinScore;
        ThirdPlaceMinScore = thirdPlaceMinScore;
    }
}
