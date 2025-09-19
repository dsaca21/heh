using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;


namespace TextAnalyzerApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);
            System.Windows.Forms.Application.Run(new MainForm());
        }
    }

    public class MainForm : System.Windows.Forms.Form
    {
        private System.Windows.Forms.TextBox inputBox;
        private System.Windows.Forms.Button analyzeBtn, pauseBtn, resumeBtn;
        private System.Windows.Forms.RadioButton showOnScreen, saveToFile;
        private System.Windows.Forms.TextBox resultBox;

        private CancellationTokenSource cts;
        private ManualResetEventSlim pauseEvent;

        public MainForm()
        {
            Width = 600;
            Height = 400;
            Text = "text analyzer";

            inputBox = new System.Windows.Forms.TextBox { Multiline = true, Width = 550, Height = 100, Top = 10, Left = 10 };
            analyzeBtn = new System.Windows.Forms.Button { Text = "аналізувати", Top = 120, Left = 10, Width = 120 };
            pauseBtn = new System.Windows.Forms.Button { Text = "зупинити", Top = 120, Left = 150, Width = 100 };
            resumeBtn = new System.Windows.Forms.Button { Text = "продовжити", Top = 120, Left = 270, Width = 120 };

            showOnScreen = new System.Windows.Forms.RadioButton { Text = "вивести на екран", Top = 160, Left = 10, Checked = true };
            saveToFile = new System.Windows.Forms.RadioButton { Text = "зберегти у файл", Top = 190, Left = 10 };

            resultBox = new System.Windows.Forms.TextBox { Multiline = true, Width = 550, Height = 120, Top = 230, Left = 10 };

            Controls.AddRange(new System.Windows.Forms.Control[]
            { inputBox, analyzeBtn, pauseBtn, resumeBtn, showOnScreen, saveToFile, resultBox });

            analyzeBtn.Click += AnalyzeBtn_Click;
            pauseBtn.Click += PauseBtn_Click;
            resumeBtn.Click += ResumeBtn_Click;

            cts = new CancellationTokenSource();
            pauseEvent = new ManualResetEventSlim(true);
        }

        private void AnalyzeBtn_Click(object sender, EventArgs e)
        {
            cts = new CancellationTokenSource();
            pauseEvent.Set();

            string text = inputBox.Text;

            Task.Run(() =>
            {
                string report = AnalyzeText(text, cts.Token);
                if (report == null) return;

                if (saveToFile.Checked)
                {
                    File.WriteAllText("report.txt", report);
                }
                else
                {
                    Invoke(new Action(() => resultBox.Text = report));
                }
            }, cts.Token);
        }

        private string AnalyzeText(string text, CancellationToken token)
        {
            pauseEvent.Wait();

            if (token.IsCancellationRequested) return null;

            int charCount = text.Length;
            int wordCount = text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
            int sentenceCount = text.Count(c => c == '.' || c == '!' || c == '?');
            int questionCount = text.Count(c => c == '?');
            int exclamCount = text.Count(c => c == '!');

            return $"Кількість речень: {sentenceCount}\r\n" +
                   $"Кількість символів: {charCount}\r\n" +
                   $"Кількість слів: {wordCount}\r\n" +
                   $"Кількість питальних речень: {questionCount}\r\n" +
                   $"Кількість окличних речень: {exclamCount}";
        }

        private void PauseBtn_Click(object sender, EventArgs e)
        {
            pauseEvent.Reset();
        }

        private void ResumeBtn_Click(object sender, EventArgs e)
        {
            pauseEvent.Set();
        }
    }
}
