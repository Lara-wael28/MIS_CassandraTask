using System;
using System.Collections.Generic;
using System.Text;

namespace MIS_CassandraTask.Models
{
    public class CourseEnrollmentModel
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public string StudentName { get; set; }
        public string CourseName { get; set; }
        public double Grade { get; set; }
    }
}
