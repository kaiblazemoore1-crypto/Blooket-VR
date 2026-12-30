using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace QuizRealmsVR
{
    public class GameBootstrap : MonoBehaviour
    {
        [Serializable]
        private class Question
        {
            public string prompt;
            public string[] answers;
            public int correct;
            public string category;

            public Question(string p, string a, string b, string c, string d, int answer, string cat)
            {
                prompt = p;
                answers = new[] { a, b, c, d };
                correct = answer;
                category = cat;
            }
        }

        private readonly List<Question> questions = new List<Question>
        {
            new Question("Which planet is known as the Red Planet?", "Venus", "Mars", "Jupiter", "Mercury", 1, "Space"),
            new Question("What is 9 × 7?", "56", "63", "72", "49", 1, "Math"),
            new Question("What does H2O represent?", "Oxygen", "Hydrogen", "Water", "Salt", 2, "Science"),
            new Question("Which animal is a mammal?", "Shark", "Dolphin", "Trout", "Octopus", 1, "Nature"),
            new Question("How many sides does a hexagon have?", "Five", "Six", "Seven", "Eight", 1, "Math"),
            new Question("Which star is closest to Earth?", "Polaris", "Sirius", "The Sun", "Vega", 2, "Space"),
            new Question("Which gas do plants absorb?", "Carbon dioxide", "Helium", "Oxygen", "Neon", 0, "Science"),
            new Question("What is the largest ocean on Earth?", "Atlantic", "Indian", "Arctic", "Pacific", 3, "Nature")
        };

        private Canvas canvas;
        private RectTransform canvasRect;
        private Font font;
        private int wallet;
        private int score;
        private int questionIndex;
        private int rewardMultiplier = 1;
        private string activeMode = "Quiz Sprint";
        private string activeSet = "Mixed Challenge";
        private string eventName = "No bonus event";
        private bool matchActive;
        private bool wheelUsedToday;
        private readonly List<Question> roundQuestions = new List<Question>();
        private const string WalletKey = "QRVR_BlockTokens";

        private void Start()
        {
            wallet = PlayerPrefs.GetInt(WalletKey, 0);
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            EnsureEventSystem();
            BuildCanvas();
            ShowMainMenu();
        }

        private void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            DontDestroyOnLoad(es);
        }

        private void BuildCanvas()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                var cameraObject = new GameObject("QuizRealms Camera");
                cam = cameraObject.AddComponent<Camera>();
                cameraObject.tag = "MainCamera";
                cameraObject.transform.position = new Vector3(0, 1.6f, -3f);
                cameraObject.transform.rotation = Quaternion.identity;
            }

            var canvasObject = new GameObject("Quiz Realms World Menu", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = cam;
            canvasRect = canvas.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(1000, 700);
            canvasRect.localScale = Vector3.one * 0.002f;
            PlaceCanvasInFrontOfCamera();
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.dynamicPixelsPerUnit = 10;
            scaler.referencePixelsPerUnit = 100;
        }

        private void PlaceCanvasInFrontOfCamera()
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            canvas.transform.position = cam.transform.position + cam.transform.forward * 2.0f;
            canvas.transform.rotation = Quaternion.LookRotation(cam.transform.position - canvas.transform.position, Vector3.up);
        }

        private void ClearCanvas()
        {
            for (int i = canvasRect.childCount - 1; i >= 0; i--)
                Destroy(canvasRect.GetChild(i).gameObject);
        }

        private Text AddText(string value, float y, int size = 34, float width = 900, float height = 70)
        {
            var go = new GameObject("Text - " + value, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(canvasRect, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0, y);
            rt.sizeDelta = new Vector2(width, height);
            var text = go.GetComponent<Text>();
            text.font = font;
            text.text = value;
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.fontStyle = FontStyle.Bold;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private Button AddButton(string label, float y, Action action, float width = 610, float height = 76)
        {
            var go = new GameObject("Button - " + label, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(canvasRect, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0, y);
            rt.sizeDelta = new Vector2(width, height);

            var image = go.GetComponent<Image>();
            image.color = new Color(0.12f, 0.34f, 0.58f, 1f);
            var button = go.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => action());

            var labelObject = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            labelObject.transform.SetParent(go.transform, false);
            var labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(16, 4);
            labelRect.offsetMax = new Vector2(-16, -4);
            var text = labelObject.GetComponent<Text>();
            text.font = font;
            text.text = label;
            text.fontSize = 30;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.fontStyle = FontStyle.Bold;
            return button;
        }

        private void ShowMainMenu()
        {
            matchActive = false;
            PlaceCanvasInFrontOfCamera();
            ClearCanvas();
            AddText("QUIZ REALMS", 285, 58);
            AddText("A VR quiz adventure  •  Block Tokens: " + wallet, 225, 25);
            AddButton("QUICK MATCH  —  QUIZ SPRINT", 125, () => StartMatch("Quiz Sprint"));
            AddButton("BROWSE LEVELS", 25, ShowLevelBrowser);
            AddButton("MARKET", -75, ShowMarket);
            AddButton("DAILY REWARD WHEEL", -175, ShowDailyWheel);
            AddButton("HOW TO PLAY", -275, ShowHelp);
            AddText("Aim with the right controller and press the trigger to select.", -335, 18);
        }

        private void ShowLevelBrowser()
        {
            ClearCanvas();
            AddText("LEVEL BROWSER", 285, 48);
            AddText("Choose a sample question set", 225, 24);
            AddButton("MIXED CHALLENGE  •  8 QUESTIONS", 125, () => StartMatch("Quiz Sprint", "Mixed Challenge"));
            AddButton("SPACE EXPLORERS", 25, () => StartMatch("Quiz Sprint", "Space"));
            AddButton("MATH MOMENT", -75, () => StartMatch("Quiz Sprint", "Math"));
            AddButton("SCIENCE & NATURE", -175, () => StartMatch("Quiz Sprint", "Science"));
            AddButton("TREASURE RUN  •  BONUS EVENTS", -275, () => StartMatch("Treasure Run", "Mixed Challenge"));
            AddButton("BACK", -345, ShowMainMenu, 300, 60);
        }

        private void ShowMarket()
        {
            ClearCanvas();
            AddText("TOKEN MARKET", 280, 48);
            AddText("Wallet: " + wallet + " Block Tokens", 215, 26);
            AddText("Prototype item: Aurora Hand Glow", 130, 28);
            AddText("A cosmetic preview unlock stored on this device.", 82, 20);
            AddButton("UNLOCK  •  25 TOKENS", -20, () =>
            {
                if (wallet < 25) { ShowNotice("Not enough tokens yet. Win a match to earn more."); return; }
                wallet -= 25;
                PlayerPrefs.SetInt(WalletKey, wallet);
                PlayerPrefs.SetInt("QRVR_AuroraGlow", 1);
                PlayerPrefs.Save();
                ShowNotice("Aurora Hand Glow unlocked!");
            });
            AddButton("BACK", -210, ShowMainMenu, 300, 65);
            AddText("Local prototype only. Online purchases and shared inventories are not active.", -300, 17);
        }

        private void ShowDailyWheel()
        {
            ClearCanvas();
            AddText("DAILY REWARD WHEEL", 280, 46);
            AddText("A free spin is available once per device-local day.", 210, 23);
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            bool alreadySpun = PlayerPrefs.GetString("QRVR_LastWheelDate", "") == today;
            if (alreadySpun)
            {
                AddText("Today's spin has already been claimed.", 35, 30);
            }
            else
            {
                AddButton("SPIN THE WHEEL", 35, () =>
                {
                    if (PlayerPrefs.GetString("QRVR_LastWheelDate", "") == today)
                    {
                        ShowNotice("Today's spin has already been claimed.");
                        return;
                    }
                    int[] prizes = { 5, 10, 15, 20, 30, 50 };
                    int prize = prizes[UnityEngine.Random.Range(0, prizes.Length)];
                    wallet += prize;
                    PlayerPrefs.SetInt(WalletKey, wallet);
                    PlayerPrefs.SetString("QRVR_LastWheelDate", today);
                    PlayerPrefs.Save();
                    ShowNotice("The wheel landed on " + prize + " Block Tokens!");
                });
            }
            AddButton("BACK", -180, ShowMainMenu, 300, 65);
            AddText("Wheel rewards are free and have no paid spins.", -280, 18);
        }

        private void ShowHelp()
        {
            ClearCanvas();
            AddText("HOW TO PLAY", 270, 48);
            AddText("1. Pick a level and game mode.", 150, 27);
            AddText("2. Aim the right controller laser at an answer.", 80, 25);
            AddText("3. Press the trigger to lock in your answer.", 10, 25);
            AddText("4. Finish the round to earn local Block Tokens.", -60, 25);
            AddText("Both controller-following hand models stay visible in the arena.", -145, 21);
            AddButton("BACK", -265, ShowMainMenu, 300, 65);
        }

        private void StartMatch(string mode, string set = "Mixed Challenge")
        {
            activeMode = mode;
            activeSet = set;
            score = 0;
            questionIndex = 0;
            rewardMultiplier = 1;
            eventName = PickBonusEvent();
            roundQuestions.Clear();

            foreach (var question in questions)
            {
                if (set == "Mixed Challenge" || question.category == set || (set == "Science" && question.category == "Nature"))
                    roundQuestions.Add(question);
            }

            if (roundQuestions.Count == 0)
                roundQuestions.AddRange(questions);
            Shuffle(roundQuestions);
            if (roundQuestions.Count > 6)
                roundQuestions.RemoveRange(6, roundQuestions.Count - 6);

            matchActive = true;
            ShowEventIntro();
        }

        private string PickBonusEvent()
        {
            int roll = UnityEngine.Random.Range(0, 100);
            if (roll < 7) { rewardMultiplier = 3; return "TRIPLE GOLD!"; }
            if (roll < 20) { rewardMultiplier = 2; return "DOUBLE GOLD!"; }
            if (roll < 34) return "GOLD RUSH! Bonus tokens are active.";
            if (roll < 47) return "FISHING FRENZY! Catch the bonus question.";
            return "No bonus event";
        }

        private void ShowEventIntro()
        {
            ClearCanvas();
            AddText(activeMode.ToUpper(), 260, 52);
            AddText(activeSet + "  •  " + roundQuestions.Count + " questions", 195, 26);
            AddText(eventName, 75, 35);
            AddText("Get ready to answer!", 10, 26);
            AddButton("START ROUND", -125, ShowQuestion);
            AddButton("LEAVE MATCH", -235, ShowMainMenu, 320, 65);
        }

        private void ShowQuestion()
        {
            if (!matchActive || questionIndex >= roundQuestions.Count)
            {
                FinishMatch();
                return;
            }

            ClearCanvas();
            Question question = roundQuestions[questionIndex];
            AddText(activeMode.ToUpper() + "  •  QUESTION " + (questionIndex + 1) + "/" + roundQuestions.Count, 290, 25);
            AddText(question.prompt, 185, 38, 900, 110);
            for (int i = 0; i < 4; i++)
            {
                int answerIndex = i;
                float y = 75 - i * 105;
                AddButton(question.answers[i], y, () => ChooseAnswer(answerIndex), 720, 82);
            }
            AddText("Score: " + score, -310, 22);
        }

        private void ChooseAnswer(int selected)
        {
            if (!matchActive) return;
            Question question = roundQuestions[questionIndex];
            bool correct = selected == question.correct;
            if (correct) score++;

            ClearCanvas();
            AddText(correct ? "CORRECT!" : "NOT QUITE!", 190, 54);
            AddText("Answer: " + question.answers[question.correct], 100, 29);
            AddText(correct ? "+1 point" : "Keep going — the next question is waiting.", 20, 24);
            AddButton(questionIndex + 1 < roundQuestions.Count ? "NEXT QUESTION" : "SEE RESULTS", -130,
                () => { questionIndex++; ShowQuestion(); });
        }

        private void FinishMatch()
        {
            matchActive = false;
            int earned = Mathf.Max(1, score * 5) * rewardMultiplier;
            if (eventName.StartsWith("GOLD RUSH")) earned += 10;
            if (eventName.StartsWith("FISHING FRENZY")) earned += 5;
            wallet += earned;
            PlayerPrefs.SetInt(WalletKey, wallet);
            PlayerPrefs.Save();

            ClearCanvas();
            AddText("MATCH COMPLETE!", 260, 52);
            AddText("You scored " + score + " / " + roundQuestions.Count, 175, 34);
            AddText("Block Tokens earned: +" + earned, 85, 32);
            AddText("Wallet balance: " + wallet, 25, 26);
            AddText(eventName, -55, 22);
            AddButton("PLAY AGAIN", -165, () => StartMatch(activeMode, activeSet));
            AddButton("MAIN MENU", -265, ShowMainMenu, 340, 65);
        }

        private void ShowNotice(string message)
        {
            ClearCanvas();
            AddText("REWARD UPDATE", 170, 46);
            AddText(message, 55, 28);
            AddButton("CONTINUE", -100, ShowMainMenu);
        }

        private static void Shuffle<T>(IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                T temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }
    }
}
