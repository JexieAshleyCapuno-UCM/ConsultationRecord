namespace ConsultationRecord.Models
{
    public class ConsultationEntry
    {
        public string RecordId { get; set; } = "";
        public string StudentName { get; set; } = "";
        public string Subject { get; set; } = "";
        public string TeacherName { get; set; } = "";
        public string Status { get; set; } = "Pending";
        public string Notes { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;
        public string Checksum { get; set; } = "";
    }
}