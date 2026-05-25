using ConsultationRecord.Models;

namespace ConsultationRecord.Helpers
{
    public static class ChecksumHelper
    {
        public static string Compute(ConsultationEntry rec)
        {
            string raw = $"{rec.RecordId}{rec.StudentName}{rec.Subject}{rec.TeacherName}{rec.Status}{rec.Notes}{rec.CreatedAt}";
            int hash = 0;
            foreach (char c in raw) hash = (hash * 31 + c) & 0xFFFFFF;
            return hash.ToString("X6");
        }
    }
}