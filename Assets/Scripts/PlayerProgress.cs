using System;
using UnityEngine;

namespace BlooketVRUnofficial
{
    /// <summary>
    /// Local prototype progression. A future online build should move balances
    /// and daily-claim validation to the authoritative backend.
    /// </summary>
    public static class PlayerProgress
    {
        private const string TokensKey = "BVRU_Tokens";
        private const string BestScoreKey = "BVRU_BestScore";
        private const string DailyClaimKey = "BVRU_DailyClaimUtc";

        public static int Tokens { get { return PlayerPrefs.GetInt(TokensKey, 0); } }
        public static int BestScore { get { return PlayerPrefs.GetInt(BestScoreKey, 0); } }

        public static int AwardMatch(int correctAnswers, int totalQuestions, int score)
        {
            int earned = Mathf.Max(1, correctAnswers * 2);
            if (totalQuestions > 0 && correctAnswers == totalQuestions)
                earned += 10;

            PlayerPrefs.SetInt(TokensKey, Tokens + earned);
            if (score > BestScore)
                PlayerPrefs.SetInt(BestScoreKey, score);
            PlayerPrefs.Save();
            return earned;
        }

        public static bool TryClaimDailyReward(out int reward)
        {
            string today = DateTime.UtcNow.ToString("yyyy-MM-dd");
            if (PlayerPrefs.GetString(DailyClaimKey, string.Empty) == today)
            {
                reward = 0;
                return false;
            }

            // Free, earnable in-game reward only. There are no paid spins.
            int[] rewards = { 5, 10, 15, 20 };
            reward = rewards[UnityEngine.Random.Range(0, rewards.Length)];
            PlayerPrefs.SetInt(TokensKey, Tokens + reward);
            PlayerPrefs.SetString(DailyClaimKey, today);
            PlayerPrefs.Save();
            return true;
        }
    }
}
