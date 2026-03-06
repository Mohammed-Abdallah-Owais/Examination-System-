using Examination_System.Answer_Classes;
using Examination_System.Exam_Classes;
using Examination_System.Questions_Classes;
using System.IO;
namespace Examination_System
{
    public enum ExamMode
    {
        Starting,Queued,Finished
    }

    internal class Program
    {
      
          static void Main(string[] args)
        {



            Answer answer_choose1 = new Answer(1, "AlAhly");
            Answer answer_choose2 = new Answer(2, "Real");
            Answer answer_choose3 = new Answer(3, "AlZamalek");


            AnswerList answerList_forChoos = new AnswerList();
            answerList_forChoos.Add(answer_choose1);
            answerList_forChoos.Add(answer_choose2);
            answerList_forChoos.Add(answer_choose3);


            TrueFalseQuestion q1 = new TrueFalseQuestion("computer ", "IBM made first computer ?", 2, true);
            TrueFalseQuestion q2 = new TrueFalseQuestion("computer ", "google made first computer ?", 2, false);
            TrueFalseQuestion q3 = new TrueFalseQuestion("Sports", "ALAhly the best club in the world ?", 2, true);

            ChooseOneQuestion q4 = new ChooseOneQuestion("sport", "who best club in Egypt", 2, answer_choose1, answerList_forChoos);
            ChooseAllQuestion q5 = new ChooseAllQuestion("sport", "who best clubs in Egypt", 2, new List<Answer>() { answer_choose1, answer_choose3 }, answerList_forChoos);

            List<Question> questionList = new List<Question>();
            questionList.Add(q1);
            questionList.Add(q2);
            questionList.Add(q3);
            questionList.Add(q4);
            questionList.Add(q5);

            var student = new Student(1,"Mohammed Abdallah");
            var student2 = new Student(2,"ali hossam");
            var student3 = new Student(3,"mona fathy");

            var subject = new Subject("MIX-Topics");
            subject.Enroll(student);
            subject.Enroll(student2);
            subject.Enroll(student3);

            PracticeExam practiceExam = new PracticeExam(10, 5, questionList, new Subject("MIX-TOPICS"));
            FinalExam finalExam = new FinalExam(10, 5, questionList, new Subject { name = "MIXED-Topic" });




            Console.WriteLine("\nSelect Exam Type:");
            Console.WriteLine("  1 - Practice");
            Console.WriteLine("  2 - Final");
            Console.Write("Enter choice: ");

            Exam selectedExam = null;
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    selectedExam = practiceExam;
                    break;
                case "2":
                    selectedExam = finalExam;
                    break;
                default:
                    Console.WriteLine("Invalid choice. Defaulting to Practice exam.");
                    selectedExam = practiceExam;
                    break;
                     }




            Console.WriteLine("-----------------------------------------");
            selectedExam.Start();
            Console.WriteLine("-----------------------------------------");

            selectedExam.ShowExam();
            selectedExam.CorrectExam();
            selectedExam.Finish();



            //finalExam.Start();
            //finalExam.ShowExam();
            //finalExam.CorrectExam();
            //finalExam.Finish();





        }
        


        

    }
}
