using ClinkManagment.Enums;

namespace ClinkManagment.Entities
{
    public class Doctor :BaseEntitiy
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DoctorTitle Title { get; set; }
        public int YearsOfExperince { get; set; }

    }
}
