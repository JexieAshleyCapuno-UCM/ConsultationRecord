using ConsultationRecord.Models;

namespace ConsultationRecord.Services
{
    public class ReportGenerator
    {
        private readonly RecordRepository _repo;
        private readonly AuditLogger _logger;
        private readonly string _reportPath;

        public ReportGenerator(RecordRepository repo, AuditLogger logger, string reportPath)
        {
            _repo = repo;
            _logger = logger;
            _reportPath = reportPath;
        }

        public void GenerateReport()
        {
            var all = _repo.GetAllIncludingInactive();
            var active = all.Where(r => r.IsActive).ToList();
            var inactive = all.Where(r => !r.IsActive).ToList();

            var lines = new List<string>
            {
                "========================================",
                "   STUDENT CONSULTATION REPORT",
                $"   Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}",
                "========================================",
                $"Total Records     : {all.Count}",
                $"Active Records    : {active.Count}",
                $"Deleted Records   : {inactive.Count}",
                "",
                "--- STATUS BREAKDOWN (Active) ---"
            };

            foreach (var grp in active.GroupBy(r => r.Status))
                lines.Add($"  {grp.Key,-15}: {grp.Count()}");

            lines.Add("");
            lines.Add("--- ACTIVE RECORDS ---");
            lines.Add($"{"ID",-10} {"Student",-20} {"Subject",-20} {"Teacher",-20} {"Status",-12} {"Date"}");
            lines.Add(new string('-', 90));

            foreach (var r in active)
                lines.Add($"{r.RecordId,-10} {r.StudentName,-20} {r.Subject,-20} {r.TeacherName,-20} {r.Status,-12} {r.CreatedAt:yyyy-MM-dd}");

            File.WriteAllLines(_reportPath, lines);

            Console.WriteLine("\n[REPORT SAVED]");
            foreach (var l in lines) Console.WriteLine(l);

            _logger.Log("REPORT", $"Report generated. Active={active.Count}, Total={all.Count}");
        }
    }
}