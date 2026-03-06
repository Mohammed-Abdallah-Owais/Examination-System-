using Examination_System.Answer_Classes;
using Examination_System.Questions_Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_System.Exam_Classes
{
    abstract class Exam
    {
        public static event EventHandler<ExamEventArgs> ExamStarted;

        protected virtual void ExamStartedFire(ExamEventArgs eventArgs)
        {
            ExamStarted?.Invoke(this,eventArgs);
        }
        public int TimeOfExam { get; set; }
        public int NumberOfQuestions { get; set; }
        public  List<Question> Questions = new List<Question>();
         public Dictionary<Question, Answer> QuestionAnswerDictionary = new Dictionary<Question, Answer>();
        public Subject Subject = new Subject();
        public ExamMode Mode;
        public int Marks = 0;
        public Exam(int timeOfExam ,int numberOfQuestions,List<Question> questions,Subject subject)
        {
            TimeOfExam = timeOfExam;
            NumberOfQuestions = numberOfQuestions;
            Questions = questions;
            Subject = subject;
      

        }

        public abstract void ShowExam();
        public virtual void Start() 
        {
            this.Mode = ExamMode.Starting;
            ExamStartedFire(new ExamEventArgs(Subject,this));
        }
        public virtual void Finish()
        {
            this.Mode = ExamMode.Finished;
        }
        public void CorrectExam() 
        {
            foreach(var item in QuestionAnswerDictionary )
            {
                if (item.Key.CheckAnswer(item.Value))
                    Marks += item.Key.Marks;
            }
        }

        public override string ToString()
        {
            return $" subject is :{Subject}Time is :{TimeOfExam}#Questions: {NumberOfQuestions}";
        }

    }
}
