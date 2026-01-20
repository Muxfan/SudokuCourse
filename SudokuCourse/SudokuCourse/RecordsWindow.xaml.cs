using System.Collections.Generic;
using System.Windows;
using SudokuCourse.Core;

namespace SudokuCourse
{
    public partial class RecordsWindow : Window
    {
        public sealed class RecordRow
        {
            public string PlayerName { get; set; }
            public string TimeText { get; set; }
            public string DateText { get; set; }

            public RecordRow(string playerName, string timeText, string dateText)
            {
                PlayerName = playerName;
                TimeText = timeText;
                DateText = dateText;
            }
        }

        public RecordsWindow(RecordsFileModel model, Difficulty diff)
        {
            InitializeComponent();

            string diffText = DifficultyToText(diff);
            HeaderText.Text = "Топ-10 (" + diffText + ")";

            List<RecordRow> rows = new List<RecordRow>();

            if (model != null)
            {
                RecordService svc = new RecordService("dummy");
                List<RecordEntry> list = svc.GetTop(model, diff);

                int i;
                for (i = 0; i < list.Count; i++)
                {
                    RecordEntry e = list[i];
                    string time = TimeFormat.ToMmSs(e.Seconds);
                    rows.Add(new RecordRow(e.PlayerName, time, e.DateText));
                }
            }

            GridRecords.ItemsSource = rows;
        }

        private static string DifficultyToText(Difficulty d)
        {
            if (d == Difficulty.Easy) return "Лёгкая";
            if (d == Difficulty.Medium) return "Средняя";
            return "Сложная";
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
