namespace StudentPortal.Models.StudentPortal
{
    public class PersonaDetails
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string Firstname { get; set; } = string.Empty;
        public string Lastname { get; set; } = string.Empty;
        public DateTime DOB { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Religion {  get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Guardian { get; set; } = string.Empty;
        public string Program { get; set; } = string.Empty;

    }
}
