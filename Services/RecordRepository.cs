using ConsultationRecord.Models;
using ConsultationRecord.Helpers;

namespace ConsultationRecord.Services
{
    public class RecordRepository
    {
        private readonly string _dataPath;
        private readonly AuditLogger _logger;
        private List<ConsultationEntry> _records = new();

        public RecordRepository(string dataPath, AuditLogger logger)
        {
            _dataPath = dataPath;
            _logger = logger;
            Load();
        }

        private void Load()
        {
            if (!File.Exists(_dataPath)) return;
            try
            {
                var lines = File.ReadAllLines(_dataPath);
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var r = ParseLine(line);
                    if (r != null) _records.Add(r);
                }
                _logger.Log("LOAD", $"Loaded {_records.Count} records from file.");
            }
            catch (Exception ex)
            {
                _logger.Log("ERROR", $"Failed to load records: {ex.Message}");
            }
        }

        private void Save()
        {
            try
            {
                var lines = _records.Select(r =>
                    $"{r.RecordId}|{r.StudentName}|{r.Subject}|{r.TeacherName}|{r.Status}|{r.Notes}|{r.CreatedAt:O}|{r.UpdatedAt:O}|{r.IsActive}|{r.Checksum}");
                File.WriteAllLines(_dataPath, lines);
            }
            catch (Exception ex)
            {
                _logger.Log("ERROR", $"Failed to save records: {ex.Message}");
            }
        }

        private ConsultationEntry? ParseLine(string line)
        {
            try
            {
                var p = line.Split('|');
                return new ConsultationEntry
                {
                    RecordId = p[0],
                    StudentName = p[1],
                    Subject = p[2],
                    TeacherName = p[3],
                    Status = p[4],
                    Notes = p[5],
                    CreatedAt = DateTime.Parse(p[6]),
                    UpdatedAt = DateTime.Parse(p[7]),
                    IsActive = bool.Parse(p[8]),
                    Checksum = p[9]
                };
            }
            catch { return null; }
        }

        public void Add(ConsultationEntry rec)
        {
            rec.RecordId = Guid.NewGuid().ToString("N")[..8].ToUpper();
            rec.CreatedAt = DateTime.Now;
            rec.UpdatedAt = DateTime.Now;
            rec.Checksum = ChecksumHelper.Compute(rec);
            _records.Add(rec);
            Save();
            _logger.Log("ADD", $"Added record ID={rec.RecordId}, Student={rec.StudentName}");
        }

        public List<ConsultationEntry> GetAll() =>
            _records.Where(r => r.IsActive).ToList();

        public List<ConsultationEntry> SearchByName(string name) =>
            _records.Where(r => r.IsActive && r.StudentName.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();

        public ConsultationEntry? FindById(string id) =>
            _records.FirstOrDefault(r => r.RecordId == id);

        public bool Update(string id, string subject, string teacher, string status, string notes)
        {
            var rec = FindById(id);
            if (rec == null || !rec.IsActive) return false;
            rec.Subject = subject;
            rec.TeacherName = teacher;
            rec.Status = status;
            rec.Notes = notes;
            rec.UpdatedAt = DateTime.Now;
            rec.Checksum = ChecksumHelper.Compute(rec);
            Save();
            _logger.Log("UPDATE", $"Updated ID={id}");
            return true;
        }

        public bool SoftDelete(string id)
        {
            var rec = FindById(id);
            if (rec == null) return false;
            rec.IsActive = false;
            rec.UpdatedAt = DateTime.Now;
            Save();
            _logger.Log("DELETE", $"Soft-deleted ID={id}");
            return true;
        }

        public bool HardDelete(string id)
        {
            var rec = FindById(id);
            if (rec == null) return false;
            _records.Remove(rec);
            Save();
            _logger.Log("HARD_DELETE", $"Hard-deleted ID={id}");
            return true;
        }

        public List<ConsultationEntry> GetAllIncludingInactive() => _records.ToList();
    }
}