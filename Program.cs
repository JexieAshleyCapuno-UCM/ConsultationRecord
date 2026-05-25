using ConsultationRecord.Models;
using ConsultationRecord.Services;
using ConsultationRecord.Helpers;

string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
Directory.CreateDirectory(dataFolder);

string dataFile = Path.Combine(dataFolder, "records.txt");
string auditFile = Path.Combine(dataFolder, "audit.log");
string reportFile = Path.Combine(dataFolder, "report.txt");

if (!File.Exists(dataFile)) File.Create(dataFile).Close();
if (!File.Exists(auditFile)) File.Create(auditFile).Close();

var logger = new AuditLogger(auditFile);
var repo = new RecordRepository(dataFile, logger);
var reporter = new ReportGenerator(repo, logger, reportFile);

logger.Log("STARTUP", "Application started.");

while (true)
{
    Console.Clear();
    Console.WriteLine("╔══════════════════════════════════════╗");
    Console.WriteLine("║  STUDENT CONSULTATION RECORD SYSTEM  ║");
    Console.WriteLine("╠══════════════════════════════════════╣");
    Console.WriteLine("║  [1] Add Consultation Record         ║");
    Console.WriteLine("║  [2] View All Records                ║");
    Console.WriteLine("║  [3] Search by Student Name          ║");
    Console.WriteLine("║  [4] Update Record                   ║");
    Console.WriteLine("║  [5] Delete Record (Soft)            ║");
    Console.WriteLine("║  [6] Generate Report                 ║");
    Console.WriteLine("║  [7] Hard Delete Record              ║");
    Console.WriteLine("║  [0] Exit                            ║");
    Console.WriteLine("╚══════════════════════════════════════╝");
    Console.Write("Choose: ");

    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1": AddRecord(repo, logger); break;
        case "2": ViewRecords(repo, logger); break;
        case "3": SearchRecords(repo, logger); break;
        case "4": UpdateRecord(repo, logger); break;
        case "5": DeleteRecord(repo, logger); break;
        case "6": reporter.GenerateReport(); Pause(); break;
        case "7": HardDeleteRecord(repo, logger); break;
        case "0":
            logger.Log("EXIT", "Application exited by user.");
            Console.WriteLine("Goodbye!"); return;
        default:
            Console.WriteLine("Invalid option."); Pause(); break;
    }
}

void AddRecord(RecordRepository repo, AuditLogger logger)
{
    Console.Clear();
    Console.WriteLine("=== ADD CONSULTATION RECORD ===");
    string studentName = PromptValidated("Student Name: ", Validator.IsValidName, "Name must be 2-100 characters.");
    string subject = PromptValidated("Subject: ", Validator.IsValidSubject, "Subject cannot be empty.");
    string teacher = PromptValidated("Teacher Name: ", Validator.IsValidName, "Name must be 2-100 characters.");
    Console.Write("Notes (optional): ");
    string notes = Console.ReadLine() ?? "";
    string status = PromptValidated("Status (Pending/Done/Cancelled): ", Validator.IsValidStatus, "Must be: Pending, Done, or Cancelled");

    var rec = new ConsultationEntry
    {
        StudentName = studentName,
        Subject = subject,
        TeacherName = teacher,
        Status = status,
        Notes = notes
    };
    repo.Add(rec);
    Console.WriteLine($"\n[SUCCESS] Record added! ID: {rec.RecordId}  Checksum: {rec.Checksum}");
    Pause();
}

void ViewRecords(RecordRepository repo, AuditLogger logger)
{
    Console.Clear();
    Console.WriteLine("=== ALL ACTIVE RECORDS ===\n");
    var records = repo.GetAll();
    logger.Log("READ", $"Viewed all records. Count={records.Count}");
    PrintTable(records);
    Pause();
}

void SearchRecords(RecordRepository repo, AuditLogger logger)
{
    Console.Clear();
    Console.Write("Enter student name to search: ");
    string name = Console.ReadLine() ?? "";
    var results = repo.SearchByName(name);
    logger.Log("READ", $"Searched by name '{name}'. Found={results.Count}");
    Console.WriteLine($"\n--- Results for '{name}' ---");
    PrintTable(results);
    Pause();
}

void UpdateRecord(RecordRepository repo, AuditLogger logger)
{
    Console.Clear();
    Console.Write("Enter Record ID to update: ");
    string id = (Console.ReadLine() ?? "").Trim().ToUpper();
    var rec = repo.FindById(id);
    if (rec == null || !rec.IsActive) { Console.WriteLine("Record not found or deleted."); Pause(); return; }
    Console.WriteLine($"Current: {rec.StudentName} | {rec.Subject} | {rec.TeacherName} | {rec.Status}");
    Console.WriteLine("(Press Enter to keep current value)\n");
    string subject = PromptOrKeep("New Subject: ", rec.Subject);
    string teacher = PromptOrKeep("New Teacher: ", rec.TeacherName);
    string status = PromptValidatedOrKeep("New Status (Pending/Done/Cancelled): ", rec.Status, Validator.IsValidStatus);
    string notes = PromptOrKeep("New Notes: ", rec.Notes);
    repo.Update(id, subject, teacher, status, notes);
    Console.WriteLine("[SUCCESS] Record updated.");
    Pause();
}

void DeleteRecord(RecordRepository repo, AuditLogger logger)
{
    Console.Clear();
    Console.Write("Enter Record ID to soft-delete: ");
    string id = (Console.ReadLine() ?? "").Trim().ToUpper();
    bool ok = repo.SoftDelete(id);
    Console.WriteLine(ok ? "[SUCCESS] Record marked as deleted." : "Record not found.");
    Pause();
}

void HardDeleteRecord(RecordRepository repo, AuditLogger logger)
{
    Console.Clear();
    Console.Write("Enter Record ID to PERMANENTLY delete: ");
    string id = (Console.ReadLine() ?? "").Trim().ToUpper();
    Console.Write("Are you sure? (yes/no): ");
    if (Console.ReadLine()?.ToLower() != "yes") { Console.WriteLine("Cancelled."); Pause(); return; }
    bool ok = repo.HardDelete(id);
    Console.WriteLine(ok ? "[SUCCESS] Record permanently deleted." : "Record not found.");
    Pause();
}

void PrintTable(List<ConsultationEntry> records)
{
    if (!records.Any()) { Console.WriteLine("No records found."); return; }
    Console.WriteLine($"{"ID",-10} {"Student",-20} {"Subject",-18} {"Teacher",-18} {"Status",-12} {"Created",-12} {"Checksum"}");
    Console.WriteLine(new string('-', 100));
    foreach (var r in records)
        Console.WriteLine($"{r.RecordId,-10} {r.StudentName,-20} {r.Subject,-18} {r.TeacherName,-18} {r.Status,-12} {r.CreatedAt:yyyy-MM-dd}  {r.Checksum}");
}

string PromptValidated(string prompt, Func<string, bool> validator, string errorMsg)
{
    while (true)
    {
        Console.Write(prompt);
        string input = Console.ReadLine() ?? "";
        if (validator(input)) return input;
        Console.WriteLine($"  [Invalid] {errorMsg}");
    }
}

string PromptOrKeep(string prompt, string current)
{
    Console.Write(prompt);
    string input = Console.ReadLine() ?? "";
    return string.IsNullOrWhiteSpace(input) ? current : input;
}

string PromptValidatedOrKeep(string prompt, string current, Func<string, bool> validator)
{
    Console.Write(prompt);
    string input = Console.ReadLine() ?? "";
    if (string.IsNullOrWhiteSpace(input)) return current;
    return validator(input) ? input : current;
}

void Pause()
{
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}