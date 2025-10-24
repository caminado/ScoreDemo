using ScoreDemo.Models;

namespace ScoreDemo.Services;

public interface IScoreDemoCalculator
{
    IReadOnlyList<UserWithPlace> CalculatePlaces(IReadOnlyList<IUserWithScore> usersWithScores, ScoreDemoMinScores ScoreDemoMinScores);
}
