using gymsystem.Entities.Enum;

namespace gymsystem.ViewModels.TrainerViewModels
{
    public class TrainerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; 
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Specialties { get; set; } = string.Empty; 
        public string HireDate { get; set; } = string.Empty; 
    }
}