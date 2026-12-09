using OnlineLearningPlatform.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineLearningPlatform.Models
{
    internal class Enrollment
    {
        // Composite key: => (StudentId, CourseId)
        public int StudentId { get; set; }
        public Students Student { get; set; } = null!;

        public int CourseId { get; set; }
        public Courses Course { get; set; } = null!;

        public DateTime EnrolledAt { get; set; }
        public int ProgressPercentage { get; set; }    
        public EnrollmentStatus Status { get; set; }
        public decimal? FinalGrade { get; set; }     
    }
}
