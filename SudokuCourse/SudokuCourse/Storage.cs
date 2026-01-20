using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;

namespace SudokuCourse
{
    [DataContract]
    public sealed class RecordEntry
    {
        [DataMember] public string PlayerName;
        [DataMember] public int Seconds;
        [DataMember] public string DateText;

        public RecordEntry()
        {
            PlayerName = "";
            Seconds = 0;
            DateText = "";
        }

        public RecordEntry(string playerName, int seconds, string dateText)
        {
            PlayerName = playerName;
            Seconds = seconds;
            DateText = dateText;
        }
    }

    [DataContract]
    public sealed class RecordsFileModel
    {
        [DataMember] public List<RecordEntry> Easy;
        [DataMember] public List<RecordEntry> Medium;
        [DataMember] public List<RecordEntry> Hard;

        public RecordsFileModel()
        {
            Easy = new List<RecordEntry>();
            Medium = new List<RecordEntry>();
            Hard = new List<RecordEntry>();
        }
    }

    public sealed class RecordService
    {
        private readonly string _filePath;

        public RecordService(string filePath)
        {
            _filePath = filePath;
        }

        public RecordsFileModel Load()
        {
            if (!File.Exists(_filePath))
            {
                return new RecordsFileModel();
            }

            using (FileStream fs = new FileStream(_filePath, FileMode.Open, FileAccess.Read))
            {
                DataContractJsonSerializer ser = new DataContractJsonSerializer(typeof(RecordsFileModel));
                object obj = ser.ReadObject(fs);

                RecordsFileModel model = obj as RecordsFileModel;
                if (model == null)
                {
                    return new RecordsFileModel();
                }

                EnsureLists(model);
                return model;
            }
        }

        public void Save(RecordsFileModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException("model");
            }

            EnsureLists(model);

            using (FileStream fs = new FileStream(_filePath, FileMode.Create, FileAccess.Write))
            {
                DataContractJsonSerializer ser = new DataContractJsonSerializer(typeof(RecordsFileModel));
                ser.WriteObject(fs, model);
            }
        }

        public void AddResult(RecordsFileModel model,
                              SudokuCourse.Core.Difficulty difficulty,
                              RecordEntry entry,
                              int maxPerDifficulty)
        {
            if (model == null)
            {
                throw new ArgumentNullException("model");
            }
            if (entry == null)
            {
                throw new ArgumentNullException("entry");
            }

            EnsureLists(model);

            List<RecordEntry> list = GetList(model, difficulty);
            list.Add(entry);

            list.Sort(CompareBySeconds);

            while (list.Count > maxPerDifficulty)
            {
                list.RemoveAt(list.Count - 1);
            }
        }

        public List<RecordEntry> GetTop(RecordsFileModel model, SudokuCourse.Core.Difficulty difficulty)
        {
            if (model == null)
            {
                throw new ArgumentNullException("model");
            }

            EnsureLists(model);
            return GetList(model, difficulty);
        }

        private static int CompareBySeconds(RecordEntry a, RecordEntry b)
        {
            if (a == null && b == null) return 0;
            if (a == null) return 1;
            if (b == null) return -1;
            return a.Seconds.CompareTo(b.Seconds);
        }

        private static List<RecordEntry> GetList(RecordsFileModel model, SudokuCourse.Core.Difficulty difficulty)
        {
            if (difficulty == SudokuCourse.Core.Difficulty.Easy) return model.Easy;
            if (difficulty == SudokuCourse.Core.Difficulty.Medium) return model.Medium;
            return model.Hard;
        }

        private static void EnsureLists(RecordsFileModel model)
        {
            if (model.Easy == null) model.Easy = new List<RecordEntry>();
            if (model.Medium == null) model.Medium = new List<RecordEntry>();
            if (model.Hard == null) model.Hard = new List<RecordEntry>();
        }
    }

    public static class TimeFormat
    {
        public static string ToMmSs(int totalSeconds)
        {
            if (totalSeconds < 0)
            {
                totalSeconds = 0;
            }

            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;

            return minutes.ToString("00") + ":" + seconds.ToString("00");
        }
    }
}
