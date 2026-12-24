using System;
using System.Windows.Forms;

namespace Otaku_Greed
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // listen for the JoyToKey buzzer keys no matter which window of the game has focus
            Buzzers.Install();

            Application.Run(new GameContext(Forms.Welcome));
        }
    }

    /// <summary>
    /// Keeps the game running until every window is closed (the same behaviour as the
    /// "When last form closes" shutdown mode the Visual Basic version used), so that
    /// closing the Welcome window does not end the game.
    /// </summary>
    internal sealed class GameContext : ApplicationContext
    {
        public GameContext(Form mainForm) : base(mainForm)
        {
        }

        protected override void OnMainFormClosed(object sender, EventArgs e)
        {
            FormCollection forms = Application.OpenForms;

            if (forms.Count > 0)
            {
                // another window is still open, make it the main window
                MainForm = forms[0];
            }
            else
            {
                base.OnMainFormClosed(sender, e);
            }
        }
    }
}
