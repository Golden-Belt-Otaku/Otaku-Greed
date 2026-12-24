using System.Windows.Forms;

namespace Otaku_Greed
{
    /// <summary>
    /// One shared instance of every window in the game. Each window is created the first
    /// time it is used and created again if it was closed, so any window can reach
    /// another one with Forms.Name (for example Forms.RightToStay.players).
    /// </summary>
    internal static class Forms
    {
        private static FiftyWon fiftyWon;
        private static FinalChoice finalChoice;
        private static FirstHalfPlayerScreen firstHalfPlayerScreen;
        private static FirstSafeHaven firstSafeHaven;
        private static MainRules mainRules;
        private static Opening opening;
        private static PostScript postScript;
        private static Question1 question1;
        private static Question2 question2;
        private static Question3 question3;
        private static Question4 question4;
        private static Question5 question5;
        private static Question6 question6;
        private static Question7 question7;
        private static Question8 question8;
        private static Questions5and6PlayerScreen questions5and6PlayerScreen;
        private static Questions7and8PlayerScreen questions7and8PlayerScreen;
        private static RightToStay rightToStay;
        private static SecondSafeHaven secondSafeHaven;
        private static SeventyFiveWon seventyFiveWon;
        private static Terminator1 terminator1;
        private static Terminator2 terminator2;
        private static Terminator3 terminator3;
        private static TwentyFiveWon twentyFiveWon;
        private static TwoHundrandWon twoHundrandWon;
        private static Victory victory;
        private static Welcome welcome;

        public static FiftyWon FiftyWon
        {
            get { return Get(ref fiftyWon); }
        }

        public static FinalChoice FinalChoice
        {
            get { return Get(ref finalChoice); }
        }

        public static FirstHalfPlayerScreen FirstHalfPlayerScreen
        {
            get { return Get(ref firstHalfPlayerScreen); }
        }

        public static FirstSafeHaven FirstSafeHaven
        {
            get { return Get(ref firstSafeHaven); }
        }

        public static MainRules MainRules
        {
            get { return Get(ref mainRules); }
        }

        public static Opening Opening
        {
            get { return Get(ref opening); }
        }

        public static PostScript PostScript
        {
            get { return Get(ref postScript); }
        }

        public static Question1 Question1
        {
            get { return Get(ref question1); }
        }

        public static Question2 Question2
        {
            get { return Get(ref question2); }
        }

        public static Question3 Question3
        {
            get { return Get(ref question3); }
        }

        public static Question4 Question4
        {
            get { return Get(ref question4); }
        }

        public static Question5 Question5
        {
            get { return Get(ref question5); }
        }

        public static Question6 Question6
        {
            get { return Get(ref question6); }
        }

        public static Question7 Question7
        {
            get { return Get(ref question7); }
        }

        public static Question8 Question8
        {
            get { return Get(ref question8); }
        }

        public static Questions5and6PlayerScreen Questions5and6PlayerScreen
        {
            get { return Get(ref questions5and6PlayerScreen); }
        }

        public static Questions7and8PlayerScreen Questions7and8PlayerScreen
        {
            get { return Get(ref questions7and8PlayerScreen); }
        }

        public static RightToStay RightToStay
        {
            get { return Get(ref rightToStay); }
        }

        public static SecondSafeHaven SecondSafeHaven
        {
            get { return Get(ref secondSafeHaven); }
        }

        public static SeventyFiveWon SeventyFiveWon
        {
            get { return Get(ref seventyFiveWon); }
        }

        public static Terminator1 Terminator1
        {
            get { return Get(ref terminator1); }
        }

        public static Terminator2 Terminator2
        {
            get { return Get(ref terminator2); }
        }

        public static Terminator3 Terminator3
        {
            get { return Get(ref terminator3); }
        }

        public static TwentyFiveWon TwentyFiveWon
        {
            get { return Get(ref twentyFiveWon); }
        }

        public static TwoHundrandWon TwoHundrandWon
        {
            get { return Get(ref twoHundrandWon); }
        }

        public static Victory Victory
        {
            get { return Get(ref victory); }
        }

        public static Welcome Welcome
        {
            get { return Get(ref welcome); }
        }

        private static T Get<T>(ref T instance) where T : Form, new()
        {
            if (instance == null || instance.IsDisposed)
            {
                instance = new T();
            }

            return instance;
        }
    }
}
