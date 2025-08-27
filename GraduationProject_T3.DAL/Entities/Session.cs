using System.ComponentModel.DataAnnotations;

namespace GraduationProject_T3.DAL.Entities
{
    public class Session
    {
        public int Id { get; set; }


        [Required]
        public DateTime StartDate { get; set; }


        [Required]
        public DateTime EndDate { get; set; }


        [Required]
        public int CourseId { get; set; }
        public Course? Course { get; set; }

        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    }
}
