using Examination_System.Questions_Classes;
using System.IO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_System
{
    internal class QuestionList : List<Question>
    {
        private readonly string _logFile;

        public QuestionList(string logFileName)
        {
            if (string.IsNullOrWhiteSpace(logFileName))
                throw new ArgumentException("Log file name cannot be null or empty.");
            _logFile = logFileName;
        }

        public new void Add(Question question)
        {
            if (question == null) throw new ArgumentNullException(nameof(question));
            base.Add(question);

            // Log to file
            using (StreamWriter writer = new StreamWriter(_logFile, append: true))
            {
                writer.WriteLine("=== Question Added ===");
                writer.WriteLine(question.ToString());
                writer.WriteLine($"Logged at: {DateTime.Now}");
                writer.WriteLine();
            }
        }
    }

}
