using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Otaku_Greed
{
    /// <summary>
    /// What one of the eight questions looks like: what it is played for, how many
    /// choices it shows and how many of them are correct.
    /// </summary>
    internal sealed class QuestionShape
    {
        internal QuestionShape(int number, string prize, int choiceCount, int answerCount)
        {
            Number = number;
            Prize = prize;
            ChoiceCount = choiceCount;
            AnswerCount = answerCount;
        }

        /// <summary>Number of the question, 1 to 8.</summary>
        public int Number { get; }

        /// <summary>What the question is played for, as it is written on the screens.</summary>
        public string Prize { get; }

        /// <summary>Number of choices the question shows (4 to 9).</summary>
        public int ChoiceCount { get; }

        /// <summary>Number of correct answers (1 for Questions 1 to 4, 4 for Questions 5 to 8).</summary>
        public int AnswerCount { get; }

        /// <summary>Number of the first choice line in the question file.</summary>
        public int FirstChoiceLine
        {
            get { return 2 + GreedQuestion.LineCount; }
        }

        /// <summary>Number of the first answer line in the question file.</summary>
        public int FirstAnswerLine
        {
            get { return FirstChoiceLine + ChoiceCount; }
        }

        /// <summary>Number of lines a question file of this question has.</summary>
        public int FileLineCount
        {
            get { return FirstAnswerLine + AnswerCount - 1; }
        }

        /// <summary>The letter of a choice, "A" for the first one.</summary>
        public static string Letter(int choice)
        {
            return ((char)('A' + choice)).ToString();
        }

        /// <summary>"4 choices, 1 answer" - the text of the Layout column on the Welcome window.</summary>
        public string Layout
        {
            get { return ChoiceCount + " choices, " + AnswerCount + (AnswerCount == 1 ? " answer" : " answers"); }
        }

        /// <summary>The layout of the question file in one sentence.</summary>
        public string FileLayout
        {
            get
            {
                string answers = AnswerCount == 1
                    ? "line " + FirstAnswerLine + " the correct answer"
                    : "lines " + FirstAnswerLine + " to " + FileLineCount + " the " + AnswerCount + " correct answers";

                return "line 1 the topic, lines 2 to 4 the question (leave unused lines blank), lines "
                    + FirstChoiceLine + " to " + (FirstAnswerLine - 1) + " the " + ChoiceCount + " choices, "
                    + answers + " (the text of the choice, or its letter)";
            }
        }
    }

    /// <summary>One question of the game, as it was read from its question file.</summary>
    internal sealed class GreedQuestion
    {
        /// <summary>Number of text lines a question has on screen.</summary>
        public const int LineCount = 3;

        internal GreedQuestion(QuestionShape shape, string topic, IList<string> lines, IList<string> choices, IList<int> answers, string sourcePath)
        {
            Shape = shape;
            Topic = topic ?? string.Empty;
            Lines = new List<string>(lines).AsReadOnly();
            Choices = new List<string>(choices).AsReadOnly();
            Answers = new List<int>(answers).AsReadOnly();
            SourcePath = sourcePath ?? string.Empty;
        }

        /// <summary>Which of the eight questions this is.</summary>
        public QuestionShape Shape { get; }

        /// <summary>The topic (line 1 of the file).</summary>
        public string Topic { get; }

        /// <summary>The three lines of the question. Unused lines are empty.</summary>
        public IList<string> Lines { get; }

        /// <summary>The choices, in the order of the file.</summary>
        public IList<string> Choices { get; }

        /// <summary>The correct choices, counted from 0, in the order of the answer lines.</summary>
        public IList<int> Answers { get; }

        /// <summary>Full path of the file the question was read from.</summary>
        public string SourcePath { get; }

        /// <summary>The text of one of the correct choices.</summary>
        public string AnswerText(int answer)
        {
            return answer < Answers.Count ? Choices[Answers[answer]] : string.Empty;
        }

        /// <summary>The number of one of the correct choices, 1 for the first choice (0 when there is none).</summary>
        public int AnswerNumber(int answer)
        {
            return answer < Answers.Count ? Answers[answer] + 1 : 0;
        }

        /// <summary>The question text on a single line.</summary>
        public string FullText
        {
            get
            {
                List<string> used = new List<string>();

                foreach (string line in Lines)
                {
                    if (line.Length > 0)
                    {
                        used.Add(line);
                    }
                }

                return string.Join(" ", used);
            }
        }

        /// <summary>A question without any text, for a question form that is opened without its file.</summary>
        internal static GreedQuestion Blank(QuestionShape shape)
        {
            string[] choices = new string[shape.ChoiceCount];
            int[] answers = new int[shape.AnswerCount];

            for (int i = 0; i < choices.Length; i++)
            {
                choices[i] = string.Empty;
            }

            for (int i = 0; i < answers.Length; i++)
            {
                answers[i] = i;
            }

            return new GreedQuestion(shape, string.Empty, new[] { string.Empty, string.Empty, string.Empty }, choices, answers, string.Empty);
        }
    }

    /// <summary>
    /// The players and the questions of the show, as they were set up on the Welcome
    /// window. They are kept here and not in a window, because the windows of the game
    /// are closed and made again while the show runs.
    /// </summary>
    internal static class GameSetup
    {
        /// <summary>Number of questions in a game.</summary>
        public const int QuestionCount = 8;

        /// <summary>Number of players who play for the right to stay. Five of them make the team.</summary>
        public const int PlayerCount = 6;

        /// <summary>The most characters a player's name can have.</summary>
        public const int NameLength = 24;

        private static readonly QuestionShape[] shapes =
        {
            new QuestionShape(1, "¥25,000", 4, 1),
            new QuestionShape(2, "¥50,000", 4, 1),
            new QuestionShape(3, "¥75,000", 5, 1),
            new QuestionShape(4, "¥100,000", 5, 1),
            new QuestionShape(5, "¥200,000", 6, 4),
            new QuestionShape(6, "¥500,000", 7, 4),
            new QuestionShape(7, "¥1,000,000", 8, 4),
            new QuestionShape(8, "¥2,000,000", 9, 4)
        };

        private static readonly GreedQuestion[] questions = new GreedQuestion[QuestionCount];
        private static string[] players = DefaultPlayers();

        /// <summary>What Question 1 to 8 looks like.</summary>
        public static QuestionShape Shape(int number)
        {
            return shapes[number - 1];
        }

        /// <summary>The six players in the order of the Welcome window, as the labels of the game show them. Never blank.</summary>
        public static string[] Players
        {
            get { return (string[])players.Clone(); }
        }

        /// <summary>
        /// Question 1 to 8 of the show. A question without text when the show was started
        /// without that question, so that a question window can always be opened.
        /// </summary>
        public static GreedQuestion Question(int number)
        {
            return questions[number - 1] ?? GreedQuestion.Blank(Shape(number));
        }

        /// <summary>
        /// The topic of Question 1 to 8 for the host's script, or the given words when its
        /// file has none.
        /// </summary>
        public static string Topic(int number, string whenBlank)
        {
            string topic = Question(number).Topic;
            return topic.Length > 0 ? ForLabel(topic) : whenBlank;
        }

        /// <summary>
        /// A name as the game keeps it: trimmed, cut to the longest name the screens are made
        /// for, and "Player 1" to "Player 6" when none was given.
        /// </summary>
        public static string CleanName(int seat, string name)
        {
            string clean = (name ?? string.Empty).Trim();

            if (clean.Length > NameLength)
            {
                int length = NameLength;

                //do not cut a character that is made of two halves in the middle
                if (char.IsHighSurrogate(clean[length - 1]))
                {
                    length -= 1;
                }

                clean = clean.Substring(0, length).Trim();
            }

            return clean.Length == 0 ? "Player " + seat : clean;
        }

        /// <summary>
        /// A text as a label or a button of the game has to be given it, so that a "&amp;" in
        /// it is shown as a "&amp;" and does not underline the letter after it.
        /// </summary>
        public static string ForLabel(string text)
        {
            return (text ?? string.Empty).Replace("&", "&&");
        }

        /// <summary>The text of a label as it reads, for a message box, which shows a "&amp;" as it is.</summary>
        public static string FromLabel(string text)
        {
            return (text ?? string.Empty).Replace("&&", "&");
        }

        /// <summary>Takes over the players and the questions the show is played with.</summary>
        public static void Start(IList<string> names, IList<GreedQuestion> showQuestions)
        {
            players = DefaultPlayers();

            for (int i = 0; i < PlayerCount; i++)
            {
                //the names go from label to label through the whole game
                players[i] = ForLabel(CleanName(i + 1, names != null && i < names.Count ? names[i] : null));
            }

            for (int i = 0; i < QuestionCount; i++)
            {
                questions[i] = showQuestions != null && i < showQuestions.Count ? showQuestions[i] : null;
            }
        }

        /// <summary>
        /// Puts a question on its host window: the three lines of the question and the
        /// choices. The texts are shown as they are written, so a "&amp;" stays a "&amp;".
        /// </summary>
        public static void ShowOnHost(GreedQuestion question, Label[] lines, ButtonBase[] choices)
        {
            for (int i = 0; i < lines.Length; i++)
            {
                lines[i].UseMnemonic = false;
                lines[i].Text = i < question.Lines.Count ? question.Lines[i] : string.Empty;
            }

            for (int i = 0; i < choices.Length; i++)
            {
                choices[i].UseMnemonic = false;
                choices[i].Text = i < question.Choices.Count ? question.Choices[i] : string.Empty;
            }
        }

        /// <summary>
        /// Takes the question that was played before off a Player Screen, so that nothing of
        /// it is left when the next question is shown piece by piece.
        /// </summary>
        public static void ClearPlayerScreen(Label[] lines, Label[] choices)
        {
            foreach (Label line in lines)
            {
                line.UseMnemonic = false;
                line.Text = string.Empty;
            }

            foreach (Label choice in choices)
            {
                choice.UseMnemonic = false;
                choice.Text = string.Empty;
                choice.ResetBackColor();
                choice.ResetForeColor();
            }
        }

        private static string[] DefaultPlayers()
        {
            string[] names = new string[PlayerCount];

            for (int i = 0; i < PlayerCount; i++)
            {
                names[i] = "Player " + (i + 1);
            }

            return names;
        }
    }
}
