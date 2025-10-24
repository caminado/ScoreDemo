using ScoreDemo.Models;

namespace ScoreDemo.Services;

public class ScoreDemoCalculator : IScoreDemoCalculator
{

    public class TopScroresContainer
    {
        public IUserWithScore FirstPlaceUser { get; private set; }
        public IUserWithScore SecondPlaceUser { get; private set; }
        public IUserWithScore ThirdPlaceUser { get; private set; }
        public const int MaxTopScoresCount = 3;

        public bool IsUserInTopScores(IUserWithScore user)
        {
            return (FirstPlaceUser != null && FirstPlaceUser.UserId == user.UserId) ||
                   (SecondPlaceUser != null && SecondPlaceUser.UserId == user.UserId) ||
                   (ThirdPlaceUser != null && ThirdPlaceUser.UserId == user.UserId);
        }

        public void UpdateTopScores(IUserWithScore user, ScoreDemoMinScores ScoreDemoMinScores)
        {
            if (FirstPlaceUser == null && user.Score >= ScoreDemoMinScores.FirstPlaceMinScore || user.Score > FirstPlaceUser?.Score)
            {
                ThirdPlaceUser = SecondPlaceUser;
                SecondPlaceUser = FirstPlaceUser;
                FirstPlaceUser = user;
            }
            else if (SecondPlaceUser == null && user.Score >= ScoreDemoMinScores.SecondPlaceMinScore || user.Score > SecondPlaceUser?.Score)
            {
                ThirdPlaceUser = SecondPlaceUser;
                SecondPlaceUser = user;
            }
            else if (ThirdPlaceUser == null && user.Score >= ScoreDemoMinScores.ThirdPlaceMinScore || user.Score > ThirdPlaceUser?.Score)
            {
                ThirdPlaceUser = user;
            }
        }

        public IReadOnlyList<UserWithPlace> GetUsers() 
        {
            var result = new List<UserWithPlace>();

            if (FirstPlaceUser != null)
            {
                result.Add(new UserWithPlace(FirstPlaceUser.UserId, 1));
            }
            if (SecondPlaceUser != null)
            {
                result.Add(new UserWithPlace(SecondPlaceUser.UserId, 2));
            }
            if (ThirdPlaceUser != null)
            {
                result.Add(new UserWithPlace(ThirdPlaceUser.UserId, 3));
            }
            return result;
        }
    }

    public IReadOnlyList<UserWithPlace> CalculatePlaces(IReadOnlyList<IUserWithScore> usersWithScores, ScoreDemoMinScores ScoreDemoMinScores)
    {
        var result = new List<UserWithPlace>(usersWithScores.Count);

        var topScoresContainer = new TopScroresContainer();

        foreach (var user in usersWithScores)
        {
            topScoresContainer.UpdateTopScores(user, ScoreDemoMinScores);
        }
        var topScoreUsers = topScoresContainer.GetUsers();
        result.AddRange(topScoreUsers);

        int placeCounter = TopScroresContainer.MaxTopScoresCount;
        foreach (var user in usersWithScores)
        {
            if (topScoresContainer.IsUserInTopScores(user))
            {
                continue;
            }

            result.Add(new UserWithPlace(user.UserId, ++placeCounter));
        }
        return result;
    }
}
