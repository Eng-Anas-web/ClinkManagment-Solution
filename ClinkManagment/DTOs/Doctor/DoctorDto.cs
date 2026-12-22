using ClinkManagment.Enums;

namespace ClinkManagment.DTOs.Doctor
{
    public class DoctorDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Title { get; set; } = null!;
        public int YearsOfExperince { get; set; }
    }
}
