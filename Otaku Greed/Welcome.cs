using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Otaku_Greed
{
    /// <summary>
    /// The first window of the game. The host types the names of the six players and
    /// imports the eight question files here, and then starts the show.
    ///
    /// The window shows the name of each file, its topic and whether it can be used. It
    /// never shows a question, a choice or an answer, so it can be on screen while
    /// people are in the room.
    /// </summary>
    public partial class Welcome : Form
    {
        private const string ImportCaption = "Import Question Files";
        private const string StartCaption = "Start The Show";

        // the room the Player Screens have for one line, in pixels, at the size of their text
        private const float ScreenFontSize = 26.25F;
        private const int QuestionLineWidth = 920;
        private const int LeftChoiceWidth = 505;
        private const int RightChoiceWidth = 410;
        private const int LastChoiceWidth = 640;

        private readonly QuestionFileResult[] files = new QuestionFileResult[GameSetup.QuestionCount];
        private readonly List<string>[] fitWarnings = new List<string>[GameSetup.QuestionCount];
        private string importRemarks = "";

        public Welcome()
        {
            InitializeComponent();
        }

        private void Welcome_Load(object sender, EventArgs e)
        {
            //one row for each question
            for (int i = 0; i < GameSetup.QuestionCount; i++)
            {
                QuestionShape shape = GameSetup.Shape(i + 1);

                ListViewItem row = new ListViewItem("Question " + shape.Number);
                row.UseItemStyleForSubItems = false;
                row.SubItems.Add(shape.Prize);
                row.SubItems.Add(shape.Layout);
                row.SubItems.Add("");
                row.SubItems.Add("");
                row.SubItems.Add("");

                QuestionList.Items.Add(row);
            }

            RefreshView();
        }

        /// <summary>The six names as they were typed, in the order of the boxes. A box that was left empty gives "".</summary>
        internal string[] GetPlayerNames()
        {
            return NameBoxes().Select(box => box.Text.Trim()).ToArray();
        }

        /// <summary>True when every question has a file that can be used.</summary>
        internal bool IsReady
        {
            get { return files.All(file => file != null && file.IsValid); }
        }

        /// <summary>
        /// Brings the chosen files into the list, each to the question its name is for. A
        /// folder stands for the text files in it. Eight or more files replace the whole list.
        /// </summary>
        internal void ImportQuestionFiles(IEnumerable<string> paths)
        {
            try
            {
                List<string> chosen = QuestionImport.OrderForImport(paths);

                if (chosen.Count == 0)
                {
                    importRemarks = "No files were imported: there are no text files (.txt) in that folder.";
                    RefreshView();
                    return;
                }

                bool[] taken = files.Select(file => file != null).ToArray();
                ImportPlan plan = QuestionImport.Plan(chosen, taken, null);

                List<int> imported = new List<int>();
                List<string> replaced = new List<string>();

                for (int i = 0; i < files.Length; i++)
                {
                    QuestionFileResult file = plan.Slots[i];

                    if (file == null)
                    {
                        if (plan.CompleteSet)
                        {
                            SetFile(i, null);
                        }

                        continue;
                    }

                    if (files[i] != null && !SamePath(files[i].SourcePath, file.SourcePath))
                    {
                        replaced.Add("Question " + (i + 1) + " (" + Path.GetFileName(files[i].SourcePath) + ")");
                    }

                    SetFile(i, file);
                    imported.Add(i + 1);
                }

                string summary;

                if (imported.Count == 0)
                {
                    summary = "None of the chosen files were imported.";
                }
                else if (imported.Count == files.Length)
                {
                    summary = imported.Count + " files were imported, one for each question.";
                }
                else if (imported.Count == 1)
                {
                    summary = "1 file was imported for " + QuestionImport.QuestionList(imported) + ".";
                }
                else
                {
                    summary = imported.Count + " files were imported for " + QuestionImport.QuestionList(imported) + ".";
                }

                if (plan.Note.Length > 0)
                {
                    summary += " " + plan.Note;
                }

                if (replaced.Count > 0)
                {
                    summary += " Replaced: " + string.Join(", ", replaced) + ".";
                }

                importRemarks = summary;
                QuestionList.SelectedItems.Clear();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException)
            {
                importRemarks = "The files could not be imported: " + ex.Message;
            }

            RefreshView();
        }

        private void ImportFiles_Click(object sender, EventArgs e)
        {
            ImportDialog.Title = ImportCaption;
            ImportDialog.Multiselect = true;
            ImportDialog.FileName = "";

            if (ImportDialog.ShowDialog(this) == DialogResult.OK)
            {
                ImportQuestionFiles(ImportDialog.FileNames);
            }
        }

        private void BrowseFile_Click(object sender, EventArgs e)
        {
            int row = SelectedRow;

            if (row < 0)
            {
                return;
            }

            ImportDialog.Title = "Choose the file for Question " + (row + 1);
            ImportDialog.Multiselect = false;
            ImportDialog.FileName = "";

            string folder = FolderFor(row);

            if (folder != null)
            {
                ImportDialog.InitialDirectory = folder;
            }

            if (ImportDialog.ShowDialog(this) == DialogResult.OK)
            {
                //the file goes to this question, whatever its name says
                SetFile(row, QuestionFile.Load(ImportDialog.FileName, row + 1));
                importRemarks = "";
                RefreshView();
            }
        }

        private void RemoveFile_Click(object sender, EventArgs e)
        {
            int row = SelectedRow;

            if (row >= 0 && files[row] != null)
            {
                SetFile(row, null);
                importRemarks = "";
                RefreshView();
            }
        }

        private void MoveUp_Click(object sender, EventArgs e)
        {
            MoveFile(SelectedRow, -1);
        }

        private void MoveDown_Click(object sender, EventArgs e)
        {
            MoveFile(SelectedRow, 1);
        }

        /// <summary>
        /// Swaps the file of a question with the one above or below it. The questions do
        /// not have the same number of choices, so both files are read again for their new place.
        /// </summary>
        private void MoveFile(int row, int step)
        {
            int other = row + step;

            if (row < 0 || other < 0 || other >= files.Length)
            {
                return;
            }

            string moved = files[row] == null ? null : files[row].SourcePath;
            string swapped = files[other] == null ? null : files[other].SourcePath;

            SetFile(other, moved == null ? null : QuestionFile.Load(moved, other + 1));
            SetFile(row, swapped == null ? null : QuestionFile.Load(swapped, row + 1));

            importRemarks = "";

            //the selection follows the file that was moved
            QuestionList.Items[other].Selected = true;
            QuestionList.Items[other].Focused = true;

            RefreshView();
        }

        private void ClearAll_Click(object sender, EventArgs e)
        {
            int count = files.Count(file => file != null);

            if (count == 0)
            {
                return;
            }

            string question = (count == 1 ? "Take the question file off the list?" : "Take all " + count + " question files off the list?")
                + Environment.NewLine + Environment.NewLine + "The files themselves are not deleted.";

            if (MessageBox.Show(this, question, "Clear All", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            for (int i = 0; i < files.Length; i++)
            {
                SetFile(i, null);
            }

            importRemarks = "";
            QuestionList.SelectedItems.Clear();
            RefreshView();
        }

        private void QuestionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshTools();
            Details.Text = SelectedRow >= 0 ? DescribeRow(SelectedRow) : Overview();
        }

        private void Welcome_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private void Welcome_DragDrop(object sender, DragEventArgs e)
        {
            string[] paths = e.Data.GetData(DataFormats.FileDrop) as string[];

            if (paths != null && paths.Length > 0)
            {
                ImportQuestionFiles(paths);
            }
        }

        /// <summary>Enter in a name box goes on to the next box, and from the last one to Start The Show.</summary>
        private void PlayerName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter || e.Modifiers != Keys.None)
            {
                return;
            }

            e.Handled = true;
            e.SuppressKeyPress = true;

            TextBox[] boxes = NameBoxes();
            int index = Array.IndexOf(boxes, sender as TextBox);

            if (index >= 0 && index < boxes.Length - 1)
            {
                boxes[index + 1].Focus();
            }
            else if (StartShow.Enabled)
            {
                StartShow.Focus();
            }
        }

        private void StartShow_Click(object sender, EventArgs e)
        {
            if (!IsReady)
            {
                RefreshView();
                return;
            }

            //read the files once more, so that a file that was corrected after the import is played as it is now
            List<int> spoiled = new List<int>();
            List<int> notReadAgain = new List<int>();

            for (int i = 0; i < files.Length; i++)
            {
                QuestionFileResult fresh = QuestionFile.Load(files[i].SourcePath, i + 1);

                if (fresh.IsValid)
                {
                    SetFile(i, fresh);
                }
                else if (fresh.Problem == QuestionFile.NotFound || fresh.Problem == QuestionFile.Unreadable)
                {
                    //the file is gone or cannot be opened right now: the copy that was imported is played
                    notReadAgain.Add(i + 1);
                }
                else
                {
                    SetFile(i, fresh);
                    spoiled.Add(i + 1);
                }
            }

            if (spoiled.Count > 0)
            {
                importRemarks = "The show was not started: the file of " + QuestionImport.QuestionList(spoiled)
                    + (spoiled.Count == 1 ? " was" : " were") + " changed after it was imported and can no longer be used. Select the row to see what is wrong.";
                QuestionList.SelectedItems.Clear();
                QuestionList.Items[spoiled[0] - 1].Selected = true;
                RefreshView();
                return;
            }

            RefreshView();

            //tell the host what there is to know before the show starts
            List<string> notices = new List<string>();

            if (notReadAgain.Count == 1)
            {
                notices.Add("The file of " + QuestionImport.QuestionList(notReadAgain) + " could not be read again. The copy imported earlier will be used.");
            }
            else if (notReadAgain.Count > 1)
            {
                notices.Add("The files of " + QuestionImport.QuestionList(notReadAgain) + " could not be read again. The copies imported earlier will be used.");
            }

            foreach (List<int> same in SameQuestions())
            {
                notices.Add(QuestionImport.QuestionList(same) + " are the same question.");
            }

            if (notices.Count > 0)
            {
                string question = string.Join(Environment.NewLine + Environment.NewLine, notices)
                    + Environment.NewLine + Environment.NewLine + "Start the show anyway?";

                if (MessageBox.Show(this, question, StartCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    return;
                }
            }

            //hand the players and the questions to the game
            GameSetup.Start(GetPlayerNames(), files.Select(file => file.Question).ToList());
            Forms.RightToStay.players = GameSetup.Players;

            //show the opening and player windows
            Forms.Opening.Show();
            Forms.FirstHalfPlayerScreen.Show();
        }

        private void Quit_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        /// <summary>
        /// Copies the JoyToKey buzzer profile to Documents\JoyToKey, where JoyToKey looks
        /// for profiles. A profile of the same name that is already there is left alone.
        /// </summary>
        private void InstallJoyToKeyProfile_Click(object sender, EventArgs e)
        {
            const string caption = "JoyToKey Buzzer Profile";

            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "JoyToKey");
            string file = Path.Combine(folder, "Otaku Greed.cfg");

            try
            {
                if (File.Exists(file))
                {
                    MessageBox.Show(this, "The profile is already installed, so it was not replaced:" + Environment.NewLine + file, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Directory.CreateDirectory(folder);

                // the profile is embedded in the exe (Installer\JoyToKey\Otaku Greed.cfg)
                using (Stream profile = typeof(Welcome).Assembly.GetManifestResourceStream("Otaku_Greed.JoyToKey.cfg"))
                using (FileStream copy = new FileStream(file, FileMode.CreateNew))
                {
                    profile.CopyTo(copy);
                }

                MessageBox.Show(this, "The profile was copied to:" + Environment.NewLine + file + Environment.NewLine + Environment.NewLine + "Start JoyToKey and select the \"Otaku Greed\" profile before the game begins.", caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, "The profile could not be copied to:" + Environment.NewLine + file + Environment.NewLine + Environment.NewLine + ex.Message, caption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private TextBox[] NameBoxes()
        {
            return new[] { PlayerName1, PlayerName2, PlayerName3, PlayerName4, PlayerName5, PlayerName6 };
        }

        private int SelectedRow
        {
            get { return QuestionList.SelectedIndices.Count > 0 ? QuestionList.SelectedIndices[0] : -1; }
        }

        private void SetFile(int row, QuestionFileResult file)
        {
            files[row] = file;
            fitWarnings[row] = file != null && file.IsValid ? FitWarnings(file.Question) : null;
        }

        /// <summary>The folder a Browse... starts in: that of the row's own file, or of the nearest row that has one.</summary>
        private string FolderFor(int row)
        {
            for (int distance = 0; distance < files.Length; distance++)
            {
                foreach (int index in new[] { row - distance, row + distance })
                {
                    if (index >= 0 && index < files.Length && files[index] != null)
                    {
                        try
                        {
                            string folder = Path.GetDirectoryName(files[index].SourcePath);

                            if (!string.IsNullOrEmpty(folder) && Directory.Exists(folder))
                            {
                                return folder;
                            }
                        }
                        catch (Exception ex) when (ex is ArgumentException || ex is PathTooLongException)
                        {
                            //no folder to start in
                        }
                    }
                }
            }

            return null;
        }

        private static bool SamePath(string first, string second)
        {
            return string.Equals(first, second, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>The other questions that hold the same file as this one.</summary>
        private List<int> RowsWithSameFile(int row)
        {
            List<int> rows = new List<int>();

            for (int i = 0; i < files.Length; i++)
            {
                if (i != row && files[i] != null && files[row] != null && SamePath(files[i].SourcePath, files[row].SourcePath))
                {
                    rows.Add(i + 1);
                }
            }

            return rows;
        }

        /// <summary>The other questions that are the same question for the players, in another file.</summary>
        private List<int> RowsWithSameQuestion(int row)
        {
            List<int> rows = new List<int>();

            for (int i = 0; i < files.Length; i++)
            {
                if (i != row && files[i] != null && files[row] != null
                    && !SamePath(files[i].SourcePath, files[row].SourcePath)
                    && QuestionFile.SameForThePlayers(files[i].Question, files[row].Question))
                {
                    rows.Add(i + 1);
                }
            }

            return rows;
        }

        /// <summary>The groups of questions that are the same question, by file or by text.</summary>
        private List<List<int>> SameQuestions()
        {
            List<List<int>> groups = new List<List<int>>();
            bool[] grouped = new bool[files.Length];

            for (int i = 0; i < files.Length; i++)
            {
                if (grouped[i] || files[i] == null)
                {
                    continue;
                }

                List<int> group = new List<int> { i + 1 };

                for (int j = i + 1; j < files.Length; j++)
                {
                    if (!grouped[j] && files[j] != null
                        && (SamePath(files[i].SourcePath, files[j].SourcePath) || QuestionFile.SameForThePlayers(files[i].Question, files[j].Question)))
                    {
                        group.Add(j + 1);
                        grouped[j] = true;
                    }
                }

                if (group.Count > 1)
                {
                    groups.Add(group);
                }
            }

            return groups;
        }

        /// <summary>
        /// The texts of a question that are probably too long for the Player Screen, which
        /// shows each line of the question and each choice on a single line.
        /// </summary>
        private static List<string> FitWarnings(GreedQuestion question)
        {
            List<string> tooLong = new List<string>();

            try
            {
                using (Font font = new Font("Microsoft Sans Serif", ScreenFontSize))
                {
                    for (int i = 0; i < question.Lines.Count; i++)
                    {
                        if (WidthOf(question.Lines[i], font) > QuestionLineWidth)
                        {
                            tooLong.Add("line " + (i + 2) + " (the question)");
                        }
                    }

                    for (int i = 0; i < question.Choices.Count; i++)
                    {
                        bool last = question.Choices.Count % 2 == 1 && i == question.Choices.Count - 1;
                        int room = last ? LastChoiceWidth : (i % 2 == 0 ? LeftChoiceWidth : RightChoiceWidth);

                        if (WidthOf(question.Choices[i], font) > room)
                        {
                            tooLong.Add("line " + (question.Shape.FirstChoiceLine + i) + " (choice " + QuestionShape.Letter(i) + ")");
                        }
                    }
                }
            }
            catch (ArgumentException)
            {
                //the text could not be measured, so nothing is said about it
                return new List<string>();
            }

            List<string> warnings = new List<string>();

            if (tooLong.Count > 0)
            {
                warnings.Add("Probably too long to fit on the Player Screen, which shows it on one line: " + string.Join(", ", tooLong) + ". Shorten the text, or look at it on the screens before the show.");
            }

            return warnings;
        }

        private static int WidthOf(string text, Font font)
        {
            if (string.IsNullOrEmpty(text))
            {
                return 0;
            }

            return TextRenderer.MeasureText(text, font, Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine).Width;
        }

        /// <summary>Everything the host should look at in the file of a question that can be used.</summary>
        private List<string> WarningsOf(int row)
        {
            List<string> warnings = new List<string>();
            QuestionFileResult file = files[row];

            if (file == null || !file.IsValid)
            {
                return warnings;
            }

            warnings.AddRange(file.Warnings);

            if (fitWarnings[row] != null)
            {
                warnings.AddRange(fitWarnings[row]);
            }

            List<int> sameFile = RowsWithSameFile(row);

            if (sameFile.Count > 0)
            {
                warnings.Add("The same file is also used for " + QuestionImport.QuestionList(sameFile) + ". Each question needs a file of its own.");
            }

            List<int> sameQuestion = RowsWithSameQuestion(row);

            if (sameQuestion.Count > 0)
            {
                warnings.Add("This is the same question as " + QuestionImport.QuestionList(sameQuestion) + ": the same question text and the same choices, in another file.");
            }

            return warnings;
        }

        private void RefreshView()
        {
            for (int i = 0; i < files.Length && i < QuestionList.Items.Count; i++)
            {
                RefreshRow(i);
            }

            int ready = files.Count(file => file != null && file.IsValid);

            if (ready == files.Length)
            {
                ReadyLine.Text = "All " + files.Length + " question files are ready.";
            }
            else
            {
                List<int> needed = new List<int>();

                for (int i = 0; i < files.Length; i++)
                {
                    if (files[i] == null || !files[i].IsValid)
                    {
                        needed.Add(i + 1);
                    }
                }

                ReadyLine.Text = ready + " of " + files.Length + " question files are ready. Still needed: " + QuestionImport.QuestionList(needed) + ".";
            }

            StartShow.Enabled = ready == files.Length;
            Remarks.Text = importRemarks;

            RefreshTools();
            Details.Text = SelectedRow >= 0 ? DescribeRow(SelectedRow) : Overview();
        }

        private void RefreshRow(int row)
        {
            ListViewItem item = QuestionList.Items[row];
            QuestionFileResult file = files[row];

            string name = "";
            string topic = "";
            string status = "No file yet";
            Color color = SystemColors.GrayText;
            string tip = "";

            if (file != null)
            {
                name = Path.GetFileName(file.SourcePath);
                tip = file.SourcePath;

                if (!file.IsValid)
                {
                    status = file.Problem.Length > 0 ? file.Problem : "Cannot be used";
                    color = Color.Firebrick;
                }
                else
                {
                    topic = file.Question.Topic.Length > 0 ? file.Question.Topic : "(no topic)";

                    if (WarningsOf(row).Count > 0)
                    {
                        status = "Ready - check";
                        color = Color.DarkGoldenrod;
                    }
                    else
                    {
                        status = "Ready";
                        color = Color.Green;
                    }
                }
            }

            item.SubItems[3].Text = name;
            item.SubItems[4].Text = topic;
            item.SubItems[5].Text = status;
            item.SubItems[5].ForeColor = color;
            item.ToolTipText = tip;
        }

        private void RefreshTools()
        {
            int row = SelectedRow;

            BrowseFile.Enabled = row >= 0;
            RemoveFile.Enabled = row >= 0 && files[row] != null;
            MoveUp.Enabled = row > 0;
            MoveDown.Enabled = row >= 0 && row < files.Length - 1;
            ClearAll.Enabled = files.Any(file => file != null);
        }

        /// <summary>What there is to say about one question and its file. It never gives the question or its answer away.</summary>
        private string DescribeRow(int row)
        {
            QuestionShape shape = GameSetup.Shape(row + 1);
            QuestionFileResult file = files[row];
            string head = "Question " + shape.Number + " (" + shape.Prize + ", " + shape.Layout + "): ";

            if (file == null)
            {
                return head + "no file yet." + Environment.NewLine
                    + "Click Browse... to choose its file, or Import Question Files... to choose all eight at once." + Environment.NewLine
                    + "Its file has " + shape.FileLineCount + " lines: " + shape.FileLayout + ".";
            }

            List<string> lines = new List<string>();

            if (!file.IsValid)
            {
                lines.Add(head + "this file cannot be used.");
                lines.Add("File: " + Path.GetFileName(file.SourcePath));
                lines.AddRange(file.Errors);
                lines.Add("Correct the file, then choose it again with Browse...");
                return string.Join(Environment.NewLine, lines);
            }

            List<string> warnings = WarningsOf(row);

            lines.Add(head + (warnings.Count > 0 ? "ready, but please check." : "ready."));
            lines.Add("File: " + Path.GetFileName(file.SourcePath));
            lines.Add("Topic: " + (file.Question.Topic.Length > 0 ? file.Question.Topic : "(no topic)"));
            lines.AddRange(warnings);

            return string.Join(Environment.NewLine, lines);
        }

        /// <summary>What there is to say about the whole list, when no question is selected.</summary>
        private string Overview()
        {
            if (files.All(file => file == null))
            {
                return "No question files yet. Click Import Question Files... and choose all eight files at once, or drop the files or their folder onto this window. Browse... chooses the file for the selected question." + Environment.NewLine
                    + "A question file is a plain text file: line 1 the topic, lines 2 to 4 the question, then one line for each choice, then the correct answer - the text of the choice or its letter. Questions 5 to 8 have four correct answers, each on a line of its own. Select a question to see how many lines its file has.";
            }

            List<string> lines = new List<string>();
            int ready = files.Count(file => file != null && file.IsValid);

            lines.Add(ready == files.Length
                ? "All " + files.Length + " question files are ready."
                : ready + " of " + files.Length + " question files are ready.");

            bool clean = ready == files.Length;

            for (int i = 0; i < files.Length; i++)
            {
                if (files[i] != null && !files[i].IsValid)
                {
                    lines.Add("Question " + (i + 1) + " (" + Path.GetFileName(files[i].SourcePath) + ") cannot be used: " + files[i].Problem + ".");
                }
                else if (files[i] != null && WarningsOf(i).Count > 0)
                {
                    lines.Add("Please check Question " + (i + 1) + " (" + Path.GetFileName(files[i].SourcePath) + "): " + WarningsOf(i)[0]);
                    clean = false;
                }
            }

            lines.Add(clean
                ? "Type the players' names if you like, then click Start The Show."
                : "Select a question to read everything about its file.");

            return string.Join(Environment.NewLine, lines);
        }
    }
}
