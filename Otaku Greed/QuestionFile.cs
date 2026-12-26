using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;

namespace Otaku_Greed
{
    /// <summary>What reading a question file gave: the question, or the reasons it cannot be used.</summary>
    internal sealed class QuestionFileResult
    {
        internal QuestionFileResult(string sourcePath, GreedQuestion question, string problem, IList<string> errors, IList<string> warnings)
        {
            SourcePath = sourcePath ?? string.Empty;
            Question = question;
            Problem = problem ?? string.Empty;
            Errors = new List<string>(errors ?? new string[0]).AsReadOnly();
            Warnings = new List<string>(warnings ?? new string[0]).AsReadOnly();
        }

        /// <summary>Full path of the file.</summary>
        public string SourcePath { get; }

        /// <summary>The question, or null when the file cannot be used.</summary>
        public GreedQuestion Question { get; }

        /// <summary>A few words on what is wrong, for the Status column ("Too few lines").</summary>
        public string Problem { get; }

        /// <summary>Why the file cannot be used, in whole sentences. They never repeat an answer.</summary>
        public IList<string> Errors { get; }

        /// <summary>Things the host should look at in a file that can be used.</summary>
        public IList<string> Warnings { get; }

        /// <summary>True when the question can be played.</summary>
        public bool IsValid
        {
            get { return Question != null; }
        }
    }

    /// <summary>
    /// Reads the question files. Each question is one plain text file, as Notepad saves it:
    ///
    ///     line 1          the topic
    ///     lines 2 to 4    the question, on up to three lines (unused lines are left blank)
    ///     next lines      the choices: 4 for Questions 1 and 2, 5 for Questions 3 and 4,
    ///                     6, 7, 8 and 9 for Questions 5, 6, 7 and 8
    ///     last lines      the correct answer (Questions 1 to 4) or the four correct answers
    ///                     (Questions 5 to 8): the text of the choice, or its letter
    ///
    /// The messages about a file never repeat its answer lines, because the Welcome
    /// window may be on screen while people are in the room.
    /// </summary>
    internal static class QuestionFile
    {
        /// <summary>A question file is never larger than this.</summary>
        public const int MaximumFileBytes = 1024 * 1024;

        /// <summary>The most characters a line of a question file can have.</summary>
        public const int MaximumLineLength = 1000;

        /// <summary>The words of the Status column for a file that is no longer there.</summary>
        public const string NotFound = "File not found";

        /// <summary>The words of the Status column for a file that cannot be opened.</summary>
        public const string Unreadable = "Cannot be read";

        /// <summary>Warning for a file that is saved in the computer's own code page.</summary>
        public const string NotSavedAsUtf8 = "The file is not saved as UTF-8, so some of its text may be shown wrongly (letters with accents, Japanese text and signs such as the yen sign). Open it in Notepad, choose Save As, pick the encoding \"UTF-8\" and import that file.";

        private static readonly Regex WhitespaceRun = new Regex(@"\s+", RegexOptions.CultureInvariant);

        // "B", "b)", "(B)", "[B]", "B.", "Choice B", "Answer: B"
        private static readonly Regex LetterAnswer = new Regex(
            @"^(?:answer\s*[:\-]?\s*)?(?:(?:choice|option|letter)\s+)?[\(\[]?(?<letter>[A-I])[\)\]]?\s*[\.\:\)]?$",
            RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

        // "Answer: ", "The correct answer is "
        private static readonly Regex AnswerLabel = new Regex(
            @"^(?:the\s+)?(?:correct\s+)?answer(?:\s+is)?\s*[:=]?\s*",
            RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

        // "B: Kyoto", "b) Kyoto", "(B) Kyoto"
        private static readonly Regex LetterAndText = new Regex(
            @"^(?:(?<letter>[A-I])\s*[:.)]|[\(\[](?<letter>[A-I])[\)\]]\s*:?)\s*(?<text>\S.*)$",
            RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

        /// <summary>Reads the file of Question 1 to 8. A file that cannot be used never throws.</summary>
        public static QuestionFileResult Load(string path, int number)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return Unusable(path, "No file chosen", "No file was chosen.");
            }

            byte[] bytes;

            try
            {
                FileInfo file = new FileInfo(path);

                if (!file.Exists)
                {
                    return Unusable(path, NotFound, "The file could not be found.");
                }

                if (file.Length > MaximumFileBytes)
                {
                    return Unusable(path, "File too large", "The file is too large to be a question file (larger than 1 MB).");
                }

                bytes = File.ReadAllBytes(path);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is NotSupportedException || ex is ArgumentException || ex is SecurityException)
            {
                return Unusable(path, Unreadable, WhyUnreadable(ex));
            }

            string kind = KindIfNotPlainText(bytes);

            if (kind != null)
            {
                return Unusable(path, "Not a text file", "This is not a plain text file" + kind + ". Open it in the program it was written with, choose Save As, pick \"Plain Text (*.txt)\" and import the file that gives.");
            }

            bool ownCodePage;
            string text = Decode(bytes, out ownCodePage);

            return Parse(text, path, number, ownCodePage ? NotSavedAsUtf8 : null);
        }

        /// <summary>Reads the text of a question file for Question 1 to 8.</summary>
        public static QuestionFileResult Parse(string text, string sourcePath, int number)
        {
            return Parse(text, sourcePath, number, null);
        }

        private static QuestionFileResult Parse(string text, string sourcePath, int number, string firstWarning)
        {
            QuestionShape shape = GameSetup.Shape(number);
            List<string> warnings = new List<string>();

            if (firstWarning != null)
            {
                warnings.Add(firstWarning);
            }

            List<string> lines = (text ?? string.Empty)
                .Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None)
                .Select(CleanLine)
                .ToList();

            //blank lines at the end are not part of the file
            while (lines.Count > 0 && lines[lines.Count - 1].Length == 0)
            {
                lines.RemoveAt(lines.Count - 1);
            }

            if (lines.Count == 0)
            {
                return Unusable(sourcePath, "File is empty", "The file is empty.");
            }

            if (lines.Count != shape.FileLineCount)
            {
                return Unusable(
                    sourcePath,
                    lines.Count < shape.FileLineCount ? "Too few lines" : "Too many lines",
                    "The file has " + lines.Count + (lines.Count == 1 ? " line" : " lines") + " but the file of Question " + number
                    + " needs " + shape.FileLineCount + ": " + shape.FileLayout + ".");
            }

            List<int> tooLong = new List<int>();

            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].Length > MaximumLineLength)
                {
                    tooLong.Add(i + 1);
                }
            }

            if (tooLong.Count > 0)
            {
                return Unusable(
                    sourcePath,
                    "Line too long",
                    (tooLong.Count == 1 ? "Line " + tooLong[0] + " is" : "Lines " + NumberList(tooLong) + " are")
                    + " too long: a line can have 1,000 characters at most.");
            }

            List<string> errors = new List<string>();
            List<string> problems = new List<string>();

            string topic = lines[0];

            if (topic.Length == 0)
            {
                warnings.Add("Line 1 (the topic) is blank.");
            }

            List<string> questionLines = lines.GetRange(1, GreedQuestion.LineCount);

            if (questionLines.All(l => l.Length == 0))
            {
                errors.Add("Lines 2 to 4 (the question) are all blank.");
                problems.Add("No question text");
            }

            List<string> choices = lines.GetRange(shape.FirstChoiceLine - 1, shape.ChoiceCount);

            for (int i = 0; i < choices.Count; i++)
            {
                if (choices[i].Length == 0)
                {
                    errors.Add("Line " + (shape.FirstChoiceLine + i) + " (choice " + QuestionShape.Letter(i) + ") is blank.");
                    problems.Add("Choice " + QuestionShape.Letter(i) + " is blank");
                }
            }

            if (errors.Count == 0 && HasSameChoiceTwice(choices))
            {
                //the question windows tell the choices apart by their text
                errors.Add("Two or more choices have the same text. Every choice needs a text of its own.");
                problems.Add("Same choice twice");
            }

            List<string> answerLines = lines.GetRange(shape.FirstAnswerLine - 1, shape.AnswerCount);
            List<int> answers = new List<int>();

            for (int i = 0; i < answerLines.Count; i++)
            {
                if (answerLines[i].Length == 0)
                {
                    errors.Add(AnswerLine(shape, i) + " is blank.");
                    problems.Add("No answer given");
                }
            }

            if (errors.Count == 0)
            {
                for (int i = 0; i < answerLines.Count; i++)
                {
                    AnswerProblem problem;
                    int choice = MatchAnswer(answerLines[i], choices, out problem);

                    answers.Add(choice);

                    if (choice >= 0)
                    {
                        continue;
                    }

                    switch (problem)
                    {
                        case AnswerProblem.SeveralChoices:
                            errors.Add(AnswerLine(shape, i) + " matches more than one choice, so the correct choice cannot be told apart.");
                            problems.Add("Answer is unclear");
                            break;
                        case AnswerProblem.LetterOrText:
                            errors.Add(AnswerLine(shape, i) + " names one choice by its letter and another by its text (it is a single letter, and that letter is also the text of another choice), so it is not clear which choice is meant. Write the letter and the text together, for example \"B: \" followed by the text of choice B.");
                            problems.Add("Answer is unclear");
                            break;
                        case AnswerProblem.LetterAndTextDisagree:
                            errors.Add(AnswerLine(shape, i) + " begins with the letter of one choice but gives the text of another, so it is not clear which choice is meant. Correct the letter or the text.");
                            problems.Add("Answer is unclear");
                            break;
                        default:
                            errors.Add(AnswerLine(shape, i) + " is not the same as any of the " + shape.ChoiceCount + " choices on lines "
                                + shape.FirstChoiceLine + " to " + (shape.FirstAnswerLine - 1) + " and is not a letter from A to "
                                + QuestionShape.Letter(shape.ChoiceCount - 1) + ".");
                            problems.Add("Answer not a choice");
                            break;
                    }
                }
            }

            if (errors.Count == 0)
            {
                //the four answers have to be four different choices
                for (int i = 0; i < answers.Count; i++)
                {
                    for (int j = 0; j < i; j++)
                    {
                        if (answers[i] == answers[j])
                        {
                            errors.Add("Lines " + (shape.FirstAnswerLine + j) + " and " + (shape.FirstAnswerLine + i)
                                + " (correct answers) name the same choice. The question needs " + shape.AnswerCount + " different correct choices.");
                            problems.Add("Same answer twice");
                        }
                    }
                }
            }

            if (errors.Count > 0)
            {
                string problem = problems.Distinct().Count() == 1 ? problems[0] : errors.Count + " problems";
                return new QuestionFileResult(sourcePath, null, problem, errors, warnings);
            }

            return new QuestionFileResult(sourcePath, new GreedQuestion(shape, topic, questionLines, choices, answers, sourcePath), null, null, warnings);
        }

        /// <summary>
        /// True when two questions are the same for the players: the same question text and
        /// the same choices. Capitals, extra blanks, line breaks and the order of the choices
        /// make no difference.
        /// </summary>
        public static bool SameForThePlayers(GreedQuestion first, GreedQuestion second)
        {
            if (first == null || second == null)
            {
                return false;
            }

            if (ReferenceEquals(first, second))
            {
                return true;
            }

            if (Plain(first.FullText) != Plain(second.FullText))
            {
                return false;
            }

            List<string> firstChoices = first.Choices.Select(Plain).OrderBy(c => c, StringComparer.Ordinal).ToList();
            List<string> secondChoices = second.Choices.Select(Plain).OrderBy(c => c, StringComparer.Ordinal).ToList();

            return firstChoices.SequenceEqual(secondChoices);
        }

        /// <summary>
        /// The text of a file, whichever of Notepad's encodings it was saved in. A file that
        /// is neither Unicode nor valid UTF-8 is read in the computer's own code page.
        /// </summary>
        public static string Decode(byte[] bytes, out bool ownCodePage)
        {
            ownCodePage = false;

            if (bytes == null || bytes.Length == 0)
            {
                return string.Empty;
            }

            if (StartsWith(bytes, 0xFF, 0xFE, 0x00, 0x00))
            {
                return new UTF32Encoding(false, true).GetString(bytes, 4, bytes.Length - 4);
            }

            if (StartsWith(bytes, 0x00, 0x00, 0xFE, 0xFF))
            {
                return new UTF32Encoding(true, true).GetString(bytes, 4, bytes.Length - 4);
            }

            if (StartsWith(bytes, 0xEF, 0xBB, 0xBF))
            {
                return Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
            }

            if (StartsWith(bytes, 0xFF, 0xFE))
            {
                return Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2);
            }

            if (StartsWith(bytes, 0xFE, 0xFF))
            {
                return Encoding.BigEndianUnicode.GetString(bytes, 2, bytes.Length - 2);
            }

            try
            {
                return new UTF8Encoding(false, true).GetString(bytes);
            }
            catch (DecoderFallbackException)
            {
                ownCodePage = true;
                return Encoding.Default.GetString(bytes);
            }
        }

        private enum AnswerProblem
        {
            None,
            NotAChoice,
            SeveralChoices,
            LetterOrText,
            LetterAndTextDisagree
        }

        /// <summary>
        /// Which choice an answer line means, counted from 0, or -1 when it cannot be told.
        /// The line is the text of the choice or its letter, as people write it: "B", "b.",
        /// "(B)", "Choice B", "Answer: B", "Kyoto", "Answer: Kyoto", "B: Kyoto".
        /// </summary>
        private static int MatchAnswer(string answer, IList<string> choices, out AnswerProblem problem)
        {
            int choice = MatchReading(answer, choices, out problem);

            if (choice >= 0 || problem != AnswerProblem.NotAChoice)
            {
                return choice;
            }

            //"Answer: Kyoto", "The correct answer is Kyoto"
            Match label = AnswerLabel.Match(answer);

            if (label.Success && label.Length < answer.Length)
            {
                choice = MatchReading(answer.Substring(label.Length), choices, out problem);

                if (choice >= 0 || problem != AnswerProblem.NotAChoice)
                {
                    return choice;
                }
            }

            problem = AnswerProblem.NotAChoice;
            return -1;
        }

        private static int MatchReading(string answer, IList<string> choices, out AnswerProblem problem)
        {
            problem = AnswerProblem.None;

            bool several;
            int byText = MatchText(answer, choices, out several);

            if (several)
            {
                problem = AnswerProblem.SeveralChoices;
                return -1;
            }

            int byLetter = -1;
            Match letter = LetterAnswer.Match(Narrow(answer));

            if (letter.Success)
            {
                byLetter = LetterIndex(letter.Groups["letter"].Value, choices.Count);
            }

            if (byText >= 0 && byLetter >= 0 && byText != byLetter)
            {
                //the line is a letter, and that letter is also the whole text of another choice
                problem = AnswerProblem.LetterOrText;
                return -1;
            }

            if (byText >= 0)
            {
                return byText;
            }

            if (byLetter >= 0)
            {
                string written = QuestionShape.Letter(byLetter);

                for (int i = 0; i < choices.Count; i++)
                {
                    if (i != byLetter && string.Equals(Plain(choices[i]), written, StringComparison.Ordinal))
                    {
                        problem = AnswerProblem.LetterOrText;
                        return -1;
                    }
                }

                return byLetter;
            }

            //"B: Kyoto" - the letter and the text have to mean the same choice
            Match both = LetterAndText.Match(Narrow(answer));

            if (both.Success)
            {
                int lettered = LetterIndex(both.Groups["letter"].Value, choices.Count);
                int texted = MatchText(both.Groups["text"].Value, choices, out several);

                if (several)
                {
                    problem = AnswerProblem.SeveralChoices;
                    return -1;
                }

                if (lettered >= 0 && texted >= 0)
                {
                    if (lettered == texted)
                    {
                        return texted;
                    }

                    problem = AnswerProblem.LetterAndTextDisagree;
                    return -1;
                }
            }

            //"Kyoto." or "Kyoto" in quotes
            string undressed = Undressed(answer);

            if (undressed != answer)
            {
                int plain = MatchText(undressed, choices, out several);

                if (several)
                {
                    problem = AnswerProblem.SeveralChoices;
                    return -1;
                }

                if (plain >= 0)
                {
                    return plain;
                }
            }

            problem = AnswerProblem.NotAChoice;
            return -1;
        }

        /// <summary>The choice with this text: as written first, then without regard to capitals and extra blanks.</summary>
        private static int MatchText(string answer, IList<string> choices, out bool several)
        {
            several = false;

            List<int> hits = new List<int>();

            for (int i = 0; i < choices.Count; i++)
            {
                if (string.Equals(choices[i], answer, StringComparison.Ordinal))
                {
                    hits.Add(i);
                }
            }

            if (hits.Count == 0)
            {
                string plain = Plain(answer);

                for (int i = 0; i < choices.Count; i++)
                {
                    if (string.Equals(Plain(choices[i]), plain, StringComparison.Ordinal))
                    {
                        hits.Add(i);
                    }
                }
            }

            if (hits.Count > 1)
            {
                several = true;
                return -1;
            }

            return hits.Count == 1 ? hits[0] : -1;
        }

        private static int LetterIndex(string letter, int choiceCount)
        {
            if (string.IsNullOrEmpty(letter))
            {
                return -1;
            }

            int index = char.ToUpperInvariant(letter[0]) - 'A';
            return index >= 0 && index < choiceCount ? index : -1;
        }

        /// <summary>A text without the quotes around it and without a full stop at its end.</summary>
        private static string Undressed(string text)
        {
            string result = WithoutFullStop(text.Trim());

            if (result.Length >= 3 && IsQuote(result[0]) && IsQuote(result[result.Length - 1]))
            {
                result = WithoutFullStop(result.Substring(1, result.Length - 2).Trim());
            }

            return result;
        }

        private static string WithoutFullStop(string text)
        {
            return text.Length >= 2 && text[text.Length - 1] == '.' ? text.Substring(0, text.Length - 1).Trim() : text;
        }

        private static bool IsQuote(char c)
        {
            return c == '"' || c == '\'' || c == '\u201C' || c == '\u201D' || c == '\u2018' || c == '\u2019' || c == '\u00AB' || c == '\u00BB';
        }

        private static bool HasSameChoiceTwice(IList<string> choices)
        {
            return choices.Select(Plain).Distinct(StringComparer.Ordinal).Count() != choices.Count;
        }

        /// <summary>A text for comparing: one blank between its words, and in capitals.</summary>
        private static string Plain(string text)
        {
            return WhitespaceRun.Replace(text ?? string.Empty, " ").Trim().ToUpperInvariant();
        }

        /// <summary>Full-width letters and signs, as a Japanese keyboard types them, as the plain ones.</summary>
        private static string Narrow(string text)
        {
            StringBuilder narrow = new StringBuilder(text.Length);

            foreach (char c in text)
            {
                narrow.Append(c >= '\uFF01' && c <= '\uFF5E' ? (char)(c - 0xFEE0) : c);
            }

            return narrow.ToString();
        }

        /// <summary>A line of the file as the game keeps it: without invisible signs, and trimmed.</summary>
        private static string CleanLine(string line)
        {
            StringBuilder clean = new StringBuilder(line.Length);

            foreach (char c in line)
            {
                if (c == '\uFEFF' || c == '\u200B' || c == '\u200E' || c == '\u200F' || c == '\0')
                {
                    continue;
                }

                clean.Append(char.IsControl(c) ? ' ' : c);
            }

            return clean.ToString().Trim();
        }

        private static string AnswerLine(QuestionShape shape, int answer)
        {
            return shape.AnswerCount == 1
                ? "Line " + shape.FirstAnswerLine + " (the correct answer)"
                : "Line " + (shape.FirstAnswerLine + answer) + " (correct answer " + (answer + 1) + ")";
        }

        private static string NumberList(IList<int> numbers)
        {
            if (numbers.Count == 1)
            {
                return numbers[0].ToString();
            }

            return string.Join(", ", numbers.Take(numbers.Count - 1)) + " and " + numbers[numbers.Count - 1];
        }

        private static string WhyUnreadable(Exception problem)
        {
            const string prefix = "The file could not be read: ";

            if (problem is UnauthorizedAccessException || problem is SecurityException)
            {
                return prefix + "Windows does not let this program open it.";
            }

            if (problem is PathTooLongException)
            {
                return prefix + "the names of the file and its folders are too long together.";
            }

            if (problem is DirectoryNotFoundException || problem is DriveNotFoundException || problem is FileNotFoundException)
            {
                return prefix + "its folder or its drive is no longer there.";
            }

            if (problem is IOException)
            {
                return prefix + "another program has it open, or its drive or network folder cannot be reached.";
            }

            return prefix + "its name or its folder has characters that Windows does not accept.";
        }

        /// <summary>What a file looks like when it is not plain text, or null when it is.</summary>
        private static string KindIfNotPlainText(byte[] bytes)
        {
            if (bytes.Length < 4)
            {
                return null;
            }

            if (StartsWith(bytes, 0x50, 0x4B, 0x03, 0x04) || StartsWith(bytes, 0xD0, 0xCF, 0x11, 0xE0))
            {
                return " (it looks like a Word document or another Office or ZIP file)";
            }

            if (StartsWith(bytes, 0x7B, 0x5C, 0x72, 0x74))
            {
                return " (it looks like a Rich Text document from WordPad or Word)";
            }

            if (StartsWith(bytes, 0x25, 0x50, 0x44, 0x46))
            {
                return " (it looks like a PDF document)";
            }

            if (StartsWith(bytes, 0x89, 0x50, 0x4E, 0x47) || StartsWith(bytes, 0xFF, 0xD8, 0xFF) || StartsWith(bytes, 0x47, 0x49, 0x46, 0x38))
            {
                return " (it looks like a picture)";
            }

            bool unicode = StartsWith(bytes, 0xFF, 0xFE) || StartsWith(bytes, 0xFE, 0xFF) || StartsWith(bytes, 0x00, 0x00, 0xFE, 0xFF);

            if (!unicode)
            {
                int length = Math.Min(bytes.Length, 4096);
                int zeros = 0;

                for (int i = 0; i < length; i++)
                {
                    if (bytes[i] == 0)
                    {
                        zeros++;
                    }
                }

                if (zeros * 100 > length)
                {
                    return string.Empty;
                }
            }

            return null;
        }

        private static bool StartsWith(byte[] bytes, params byte[] start)
        {
            if (bytes.Length < start.Length)
            {
                return false;
            }

            for (int i = 0; i < start.Length; i++)
            {
                if (bytes[i] != start[i])
                {
                    return false;
                }
            }

            return true;
        }

        private static QuestionFileResult Unusable(string path, string problem, string error)
        {
            return new QuestionFileResult(path, null, problem, new[] { error }, null);
        }
    }

    /// <summary>Which of the chosen files becomes which question.</summary>
    internal sealed class ImportPlan
    {
        internal ImportPlan(QuestionFileResult[] slots, bool completeSet, IList<string> skipped, string note)
        {
            Slots = slots;
            CompleteSet = completeSet;
            Skipped = new List<string>(skipped).AsReadOnly();
            Note = note ?? string.Empty;
        }

        /// <summary>One entry for each question: the file the chosen files have for it, or null.</summary>
        public QuestionFileResult[] Slots { get; }

        /// <summary>True when eight or more files were chosen: they replace the whole list.</summary>
        public bool CompleteSet { get; }

        /// <summary>The chosen files that were left out.</summary>
        public IList<string> Skipped { get; }

        /// <summary>What the host should know about how the files were placed, or "".</summary>
        public string Note { get; }
    }

    /// <summary>
    /// Puts chosen files in their places by the numbers in their names: "Question 3.txt",
    /// "Q3.txt", "3 - Studio Ghibli.txt" and "Anime Quiz 03.txt" are all Question 3. A
    /// number after the word "Question" or "Q" comes first, then the number the name
    /// begins with, then the last number in the name. Files without a usable number take
    /// the questions that are still free, in the order of their names.
    /// </summary>
    internal static class QuestionImport
    {
        private static readonly Regex NumberAfterTheWord = new Regex(
            @"(?<![A-Za-z])q(?:uestions?)?(?:\s*(?:no\.?|nr\.?|number|#))?[\s._\-#(\[]*(?<digits>\d+)",
            RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

        private static readonly Regex NumberInFront = new Regex(@"^[^\p{L}\p{Nd}]*(?<digits>\d+)(?![\p{L}\p{Nd}])", RegexOptions.CultureInvariant);

        private static readonly Regex AnyNumber = new Regex(@"\d+", RegexOptions.CultureInvariant);

        /// <summary>
        /// Plans the import of the chosen files.
        /// </summary>
        /// <param name="paths">the chosen files; a folder stands for the text files in it</param>
        /// <param name="taken">for each question, whether the list already has a file for it</param>
        /// <param name="load">reads a file for a question (QuestionFile.Load when null)</param>
        public static ImportPlan Plan(IEnumerable<string> paths, IList<bool> taken, Func<string, int, QuestionFileResult> load)
        {
            const int count = GameSetup.QuestionCount;

            if (load == null)
            {
                load = QuestionFile.Load;
            }

            List<string> chosen = OrderForImport(paths);
            bool completeSet = chosen.Count >= count;

            QuestionFileResult[] slots = new QuestionFileResult[count];
            List<string> skipped = new List<string>();
            List<string> notes = new List<string>();

            if (chosen.Count > count)
            {
                notes.Add(chosen.Count + " files were chosen but a game has " + count + " questions.");
            }

            //the files that are named for a question
            List<string>[] named = new List<string>[count];
            List<string> unnamed = new List<string>();
            List<string> byBareNumber = new List<string>();

            foreach (string path in chosen)
            {
                bool bare;
                int number = QuestionNumber(Path.GetFileNameWithoutExtension(path), out bare);

                if (number == 0)
                {
                    unnamed.Add(path);
                    continue;
                }

                if (named[number - 1] == null)
                {
                    named[number - 1] = new List<string>();
                }

                named[number - 1].Add(path);

                if (bare)
                {
                    byBareNumber.Add(path);
                }
            }

            bool anyNamed = false;

            for (int i = 0; i < count; i++)
            {
                if (named[i] == null)
                {
                    continue;
                }

                anyNamed = true;

                //of several files for one question: a usable one first, then the shorter name
                List<QuestionFileResult> candidates = named[i].Select(p => load(p, i + 1)).ToList();
                QuestionFileResult winner = candidates
                    .OrderBy(c => c.IsValid ? 0 : 1)
                    .ThenBy(c => Path.GetFileName(c.SourcePath).Length)
                    .First();

                slots[i] = winner;

                List<string> others = candidates.Where(c => c != winner).Select(c => c.SourcePath).ToList();

                if (others.Count > 0)
                {
                    skipped.AddRange(others);
                    byBareNumber.RemoveAll(p => others.Contains(p));
                    notes.Add(candidates.Count + " of the chosen files are named for Question " + (i + 1) + ": "
                        + Path.GetFileName(winner.SourcePath) + " was used and " + NameList(others)
                        + (others.Count == 1 ? " was" : " were") + " left out.");
                }
            }

            //files without a number take the questions that are still free, in the order of their names
            List<int> free = new List<int>();

            for (int i = 0; i < count; i++)
            {
                if (slots[i] == null && (completeSet || taken == null || i >= taken.Count || !taken[i]))
                {
                    free.Add(i);
                }
            }

            List<string> placed = new List<string>();
            List<int> places = new List<int>();
            List<string> leftOver = new List<string>();

            foreach (string path in unnamed)
            {
                if (free.Count == 0)
                {
                    leftOver.Add(path);
                    continue;
                }

                int slot = free[0];
                free.RemoveAt(0);

                slots[slot] = load(path, slot + 1);
                placed.Add(path);
                places.Add(slot + 1);
            }

            if (placed.Count > 0)
            {
                if (anyNamed)
                {
                    notes.Add(NameList(placed) + (placed.Count == 1
                        ? " has no question number from 1 to " + count + " in its name and was put at the first free place: "
                        : " have no question number from 1 to " + count + " in their names and were put at the first free places: ")
                        + QuestionList(places) + ".");
                }
                else if (placed.Count > 1)
                {
                    notes.Add("None of the chosen files has a question number from 1 to " + count + " in its name, so they were taken in the order of their names.");
                }
            }

            if (leftOver.Count > 0)
            {
                skipped.AddRange(leftOver);
                notes.Add(NameList(leftOver) + (leftOver.Count == 1
                    ? " was not imported: its name has no question number from 1 to " + count + " and no question was free."
                    : " were not imported: their names have no question number from 1 to " + count + " and no question was free.")
                    + " Use Browse... to replace the file of a question, or Clear All to start a new list.");
            }

            if (completeSet)
            {
                List<int> gaps = new List<int>();

                for (int i = 0; i < count; i++)
                {
                    if (slots[i] == null)
                    {
                        gaps.Add(i + 1);
                    }
                }

                if (gaps.Count > 0)
                {
                    notes.Add("No chosen file is for " + QuestionList(gaps) + ", which " + (gaps.Count == 1 ? "has" : "have") + " no file now.");
                }
            }

            if (byBareNumber.Count == 1)
            {
                notes.Add(Path.GetFileName(byBareNumber[0]) + " was taken for the question whose number is in its name.");
            }
            else if (byBareNumber.Count > 1)
            {
                notes.Add(NameList(byBareNumber) + " were each taken for the question whose number is in its name.");
            }

            return new ImportPlan(slots, completeSet, skipped, string.Join(" ", notes));
        }

        /// <summary>
        /// The chosen files in the order of their names ("Question 2" before "Question 10"),
        /// each file once. A folder stands for the text files directly in it.
        /// </summary>
        public static List<string> OrderForImport(IEnumerable<string> paths)
        {
            List<string> files = new List<string>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (string path in paths ?? new string[0])
            {
                if (string.IsNullOrWhiteSpace(path))
                {
                    continue;
                }

                IEnumerable<string> found = new[] { path };

                try
                {
                    if (Directory.Exists(path))
                    {
                        found = Directory.GetFiles(path, "*.txt");
                    }
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException || ex is SecurityException)
                {
                    found = new string[0];
                }

                foreach (string file in found)
                {
                    string full = FullPath(file);

                    if (seen.Add(full))
                    {
                        files.Add(full);
                    }
                }
            }

            return files
                .OrderBy(f => Path.GetFileName(f), NaturalStringComparer.Instance)
                .ThenBy(f => f, NaturalStringComparer.Instance)
                .ToList();
        }

        /// <summary>
        /// The question a file name is for, 1 to 8, or 0 when the name does not say.
        /// </summary>
        /// <param name="name">the name of the file without its extension</param>
        /// <param name="bare">true when the number neither follows "Question" or "Q" nor begins the name</param>
        public static int QuestionNumber(string name, out bool bare)
        {
            bare = false;

            if (string.IsNullOrEmpty(name))
            {
                return 0;
            }

            //"Question 3", "Q3", "question_03", "Question no. 3"
            MatchCollection worded = NumberAfterTheWord.Matches(name);

            if (worded.Count > 0)
            {
                foreach (Match match in worded)
                {
                    int number = InRange(match.Groups["digits"].Value);

                    if (number > 0)
                    {
                        return number;
                    }
                }

                //"Question 16" is for no question
                return 0;
            }

            //"3 - Studio Ghibli", "03. Naruto"
            Match front = NumberInFront.Match(name);

            if (front.Success && InRange(front.Groups["digits"].Value) > 0)
            {
                return InRange(front.Groups["digits"].Value);
            }

            //"Anime Quiz 03": the last number in the name
            MatchCollection numbers = AnyNumber.Matches(name);

            if (numbers.Count > 0)
            {
                int number = InRange(numbers[numbers.Count - 1].Value);

                if (number > 0)
                {
                    bare = true;
                    return number;
                }
            }

            return 0;
        }

        /// <summary>"Question 4" or "Questions 4, 6 and 8".</summary>
        public static string QuestionList(IList<int> numbers)
        {
            if (numbers.Count == 1)
            {
                return "Question " + numbers[0];
            }

            return "Questions " + string.Join(", ", numbers.Take(numbers.Count - 1)) + " and " + numbers[numbers.Count - 1];
        }

        /// <summary>The names of up to five files, and how many more there are.</summary>
        public static string NameList(IList<string> paths)
        {
            string names = string.Join(", ", paths.Take(5).Select(p => Path.GetFileName(p)));
            return paths.Count > 5 ? names + " and " + (paths.Count - 5) + " more" : names;
        }

        private static int InRange(string digits)
        {
            int number;

            if (digits.Length <= 9 && int.TryParse(digits, out number) && number >= 1 && number <= GameSetup.QuestionCount)
            {
                return number;
            }

            return 0;
        }

        private static string FullPath(string path)
        {
            try
            {
                return Path.GetFullPath(path);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException || ex is PathTooLongException || ex is SecurityException)
            {
                return path;
            }
        }
    }

    /// <summary>Compares names the way people read them: "Question 2" comes before "Question 10".</summary>
    internal sealed class NaturalStringComparer : IComparer<string>
    {
        public static readonly NaturalStringComparer Instance = new NaturalStringComparer();

        public int Compare(string x, string y)
        {
            x = x ?? string.Empty;
            y = y ?? string.Empty;

            int i = 0;
            int j = 0;

            while (i < x.Length && j < y.Length)
            {
                if (IsDigit(x[i]) && IsDigit(y[j]))
                {
                    int startX = i;
                    int startY = j;

                    while (i < x.Length && IsDigit(x[i]))
                    {
                        i++;
                    }

                    while (j < y.Length && IsDigit(y[j]))
                    {
                        j++;
                    }

                    string runX = x.Substring(startX, i - startX).TrimStart('0');
                    string runY = y.Substring(startY, j - startY).TrimStart('0');

                    if (runX.Length != runY.Length)
                    {
                        return runX.Length < runY.Length ? -1 : 1;
                    }

                    int byValue = string.CompareOrdinal(runX, runY);

                    if (byValue != 0)
                    {
                        return byValue;
                    }

                    continue;
                }

                char a = char.ToUpperInvariant(x[i]);
                char b = char.ToUpperInvariant(y[j]);

                if (a != b)
                {
                    return a < b ? -1 : 1;
                }

                i++;
                j++;
            }

            int rest = (x.Length - i).CompareTo(y.Length - j);
            return rest != 0 ? rest : string.CompareOrdinal(x, y);
        }

        //only the plain digits count as numbers, so that the order is the same whichever way the names arrive
        private static bool IsDigit(char c)
        {
            return c >= '0' && c <= '9';
        }
    }
}
