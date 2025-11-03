using System;

namespace FeeManage.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal FeeAmount { get; set; }
        public DateTime SubmissionDate { get; set; }
    }
}
