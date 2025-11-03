using Microsoft.EntityFrameworkCore;

namespace demoMVCapp.Models
{
    public class StudentsDBcontext : DbContext
    {
        public StudentsDBcontext()
        {

        }

        public StudentsDBcontext(DbContextOptions<StudentsDBcontext> options)
      : base(options)
        {
  
        }
        public virtual DbSet<Student> Students { get; set; }
    }
}
