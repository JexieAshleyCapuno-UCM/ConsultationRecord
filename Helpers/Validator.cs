namespace ConsultationRecord.Helpers
{
    public static class Validator
    {
        public static bool IsValidName(string name) =>
            !string.IsNullOrWhiteSpace(name) && name.Length >= 2 && name.Length <= 100;

        public static bool IsValidStatus(string status) =>
            status == "Pending" || status == "Done" || status == "Cancelled";

        public static bool IsValidSubject(string subject) =>
            !string.IsNullOrWhiteSpace(subject) && subject.Length >= 2;
    }
}