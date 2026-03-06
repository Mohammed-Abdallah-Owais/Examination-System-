using Examination_System.Exam_Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_System
{
    internal class Student
    {
        public int id { get; set; } 
        public string name {  get; set; }

        public Student( int id, string name)
        {
            this.name = name;
            this.id = id;
        }

        public void OnExamStarted(object sender, ExamEventArgs e)
        {
            if(sender is Exam other)
            {
                Console.WriteLine($"Exam of the {other.Subject} started ,notify {name} ");
            }
            
        }
    }
}
