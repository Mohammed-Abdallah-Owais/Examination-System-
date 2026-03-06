using Examination_System.Exam_Classes;
using System;
using System.Collections.Generic;
using System.Text;


namespace Examination_System
{
    internal class Subject
    {
        public string name {  get; set; }
         List<Student> students  = new List<Student>(); 
        public Subject() { }
        public Subject(string _name) 
        {
           name = _name;
        }

        public void Enroll(Student student)
        {
            Exam.ExamStarted += student.OnExamStarted;
            students.Add(student);
        }

        public override string ToString()
        {
            return $"{name}";
        }

        //public void NotifyStudents()
    }
}
