using System;
using System.Collections.Generic;

namespace BlooketVRUnofficial
{
    [Serializable]
    public class QuizQuestionData
    {
        public string prompt;
        public string[] answers;
        public int correctAnswerIndex;
        public string explanation;

        public QuizQuestionData(string prompt, string[] answers, int correctAnswerIndex, string explanation)
        {
            this.prompt = prompt;
            this.answers = answers;
            this.correctAnswerIndex = correctAnswerIndex;
            this.explanation = explanation;
        }
    }

    public static class StarterQuestionSet
    {
        public static List<QuizQuestionData> Create()
        {
            return new List<QuizQuestionData>
            {
                new QuizQuestionData(
                    "Which planet is known as the Red Planet?",
                    new[] { "Venus", "Mars", "Jupiter", "Mercury" }, 1,
                    "Mars looks reddish because iron-rich minerals in its soil have rusted."),
                new QuizQuestionData(
                    "What is 8 x 7?",
                    new[] { "54", "48", "56", "64" }, 2,
                    "Eight groups of seven make fifty-six."),
                new QuizQuestionData(
                    "Which gas do plants take in during photosynthesis?",
                    new[] { "Oxygen", "Carbon dioxide", "Hydrogen", "Helium" }, 1,
                    "Plants use carbon dioxide, water, and light to make sugars."),
                new QuizQuestionData(
                    "How many sides does a hexagon have?",
                    new[] { "Five", "Six", "Seven", "Eight" }, 1,
                    "A hexagon is a six-sided polygon."),
                new QuizQuestionData(
                    "Which ocean is the largest?",
                    new[] { "Atlantic", "Indian", "Arctic", "Pacific" }, 3,
                    "The Pacific Ocean is the largest and deepest ocean basin.")
            };
        }
    }
}
