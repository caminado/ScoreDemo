using ScoreDemo.Models;
using ScoreDemo.Services;

namespace ScoreDemo.Tests;

public class ScoreDemoCalculatorTests
{
    private readonly IScoreDemoCalculator _ScoreDemoCalculator = new ScoreDemoCalculator();

    #region Default Tests
    // 2 3 4
    [Fact]
    public void EnoughScoreForAllThreePlaces()
    {
        var minScores = new ScoreDemoMinScores(100, 50, 10);
        var usersWithScores = new List<User>
        {
            new(userId: 1, score: 3),
            new(userId: 2, score: 100),
            new(userId: 3, score: 50),
            new(userId: 4, score: 10),
            new(userId: 5, score: 9)
        };

        var result = _ScoreDemoCalculator.CalculatePlaces(usersWithScores, minScores);

        var expectedResult = new List<UserWithPlace>
        {
            new(userId: 2, place: 1),
            new(userId: 3, place: 2),
            new(userId: 4, place: 3),
            new(userId: 1, place: 4),
            new(userId: 5, place: 5)
        };

        Assert.True(CheckResult(result, expectedResult));
    }

    // 4 5 6
    [Fact]
    public void NotEnoughScoreForFirstPlaces()
    {
        var minScores = new ScoreDemoMinScores(100, 50, 10);
        var usersWithScores = new List<User>
        {
            new(userId: 1, score: 3),
            new(userId: 2, score: 2),
            new(userId: 3, score: 1)
        };

        var result = _ScoreDemoCalculator.CalculatePlaces(usersWithScores, minScores);

        var expectedResult = new List<UserWithPlace>
        {
            new(userId: 1, place: 4),
            new(userId: 2, place: 5),
            new(userId: 3, place: 6)
        };

        Assert.True(CheckResult(result, expectedResult));
    }

    // 1 4 5 6
    [Fact]
    public void OnlyFirstPlaceAndLowScores()
    {
        var minScores = new ScoreDemoMinScores(100, 50, 10);
        var usersWithScores = new List<User>
        {
            new(userId: 1, score: 100),
            new(userId: 2, score: 3),
            new(userId: 3, score: 2),
            new(userId: 4, score: 1)
        };

        var result = _ScoreDemoCalculator.CalculatePlaces(usersWithScores, minScores);

        var expectedResult = new List<UserWithPlace>
        {
            new(userId: 1, place: 1),
            new(userId: 2, place: 4),
            new(userId: 3, place: 5),
            new(userId: 4, place: 6)
        };

        Assert.True(CheckResult(result, expectedResult));
    }

    // 1
    [Fact]
    public void OnlyFirstPlace()
    {
        var minScores = new ScoreDemoMinScores(100, 50, 10);
        var usersWithScores = new List<User>
        {
            new(userId: 1, score: 111)
        };

        var result = _ScoreDemoCalculator.CalculatePlaces(usersWithScores, minScores);

        var expectedResult = new List<UserWithPlace>
        {
            new(userId: 1, place: 1)
        };

        Assert.True(CheckResult(result, expectedResult));
    }

    // 2
    [Fact]
    public void TwoCandidatesForTheFirstPlace()
    {
        var minScores = new ScoreDemoMinScores(100, 50, 10);
        var usersWithScores = new List<User>
        {
            new(userId: 1, score: 111),
            new(userId: 2, score: 211)
        };

        var result = _ScoreDemoCalculator.CalculatePlaces(usersWithScores, minScores);

        var expectedResult = new List<UserWithPlace>
        {
            new(userId: 1, place: 2),
            new(userId: 2, place: 1)
        };

        Assert.True(CheckResult(result, expectedResult));
    }

    // 2 3 1
    [Fact]
    public void OnlyFirstAndThirdPlaceAndLowScores()
    {
        var minScores = new ScoreDemoMinScores(100, 50, 10);
        var usersWithScores = new List<User>
        {
            new(userId: 1, score: 1),
            new(userId: 2, score: 151),
            new(userId: 3, score: 11)
        };

        var result = _ScoreDemoCalculator.CalculatePlaces(usersWithScores, minScores);

        var expectedResult = new List<UserWithPlace>
        {
            new(userId: 2, place: 1),
            new(userId: 3, place: 3),
            new(userId: 1, place: 4)
        };

        Assert.True(CheckResult(result, expectedResult));
    }

    // 2 3 1
    [Fact]
    public void OnlySecondAndThirdPlaceAndLowScores()
    {
        var minScores = new ScoreDemoMinScores(100, 50, 10);
        var usersWithScores = new List<User>
        {
            new(userId: 1, score: 1),
            new(userId: 2, score: 51),
            new(userId: 3, score: 11)
        };

        var result = _ScoreDemoCalculator.CalculatePlaces(usersWithScores, minScores);

        var expectedResult = new List<UserWithPlace>
        {
            new(userId: 2, place: 2),
            new(userId: 3, place: 3),
            new(userId: 1, place: 4)
        };

        Assert.True(CheckResult(result, expectedResult));
    }

    // 2
    [Fact]
    public void OnlySecondPlace()
    {
        var minScores = new ScoreDemoMinScores(100, 50, 10);
        var usersWithScores = new List<User>
        {
            new(userId: 1, score: 55)
        };

        var result = _ScoreDemoCalculator.CalculatePlaces(usersWithScores, minScores);

        var expectedResult = new List<UserWithPlace>
        {
            new(userId: 1, place: 2)
        };

        Assert.True(CheckResult(result, expectedResult));
    }

    // 3
    [Fact]
    public void OnlyThirdlace()
    {
        var minScores = new ScoreDemoMinScores(100, 50, 10);
        var usersWithScores = new List<User>
        {
            new(userId: 1, score: 15)
        };

        var result = _ScoreDemoCalculator.CalculatePlaces(usersWithScores, minScores);

        var expectedResult = new List<UserWithPlace>
        {
            new(userId: 1, place: 3)
        };

        Assert.True(CheckResult(result, expectedResult));
    }

    [Fact]
    public void DontFailOnEmptyList()
    {
        var minScores = new ScoreDemoMinScores(100, 50, 10);
        var usersWithScores = new List<User>
        {
            
        };

        var result = _ScoreDemoCalculator.CalculatePlaces(usersWithScores, minScores);

        var expectedResult = new List<UserWithPlace>
        {
            
        };

        Assert.True(CheckResult(result, expectedResult));
    }
    #endregion

    #region Helper Methods

    private static bool CheckResult(IReadOnlyList<UserWithPlace>? result, IReadOnlyList<UserWithPlace> expectedResult)
    {
        if (result == null)
        {
            return false;
        }

        List<UserWithPlace> resultList;
        try
        {
            resultList = result.ToList();
        }
        catch
        {
            return false;
        }

        var expectedResultList = expectedResult.ToList();
        if (resultList.Count != expectedResultList.Count)
        {
            return false;
        }

        foreach (var expectedResultUser in expectedResultList)
        {
            var resultUser = resultList.FirstOrDefault(e => e?.UserId == expectedResultUser.UserId);
            if (resultUser == null || resultUser.Place != expectedResultUser.Place)
            {
                return false;
            }
        }

        return true;
    }

    #endregion
}
