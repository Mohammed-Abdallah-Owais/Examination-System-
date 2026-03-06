namespace Examination_System.Exam_Classes
{
    internal class ExamEventArgs
    {
        public Subject Subject { get; set; }=new Subject();
        public Exam Exam { get; set; }

        public ExamEventArgs(Subject subject, Exam exam)
        {
            Subject = subject;
            Exam = exam;
        }
    }
}