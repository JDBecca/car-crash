using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarCrash;

public interface IScoreRepository
{
    Task<bool> SaveScoreAsync(int userId, int score, DateTime currentDate);
    Task<List<ScoreboardEntry>> GetScoreboardAsync(int maxRows);

}