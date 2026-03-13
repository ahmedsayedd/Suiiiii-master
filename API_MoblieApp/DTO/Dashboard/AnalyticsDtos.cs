namespace SIRS_API.DTO.Dashboard
{
    public class MonthlyIncidentDto
    {
        public string Month { get; set; } = string.Empty;
        public int Incidents { get; set; }
        public int Resolved { get; set; }
    }

    public class CategoryIncidentDto
    {
        public string Name { get; set; } = string.Empty;
        public int Count { get; set; }
        public string? Color { get; set; }
    }
}

