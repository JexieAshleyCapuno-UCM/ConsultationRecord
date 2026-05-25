namespace ConsultationRecord.Services
{
    public class AuditLogger
    {
        private readonly string _logPath;

        public AuditLogger(string logPath)
        {
            _logPath = logPath;
        }

        public void Log(string action, string details)
        {
            try
            {
                string entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{action}] {details}";
                File.AppendAllText(_logPath, entry + Environment.NewLine);
            }
            catch { /* silently fail to not crash the app */ }
        }
    }
}