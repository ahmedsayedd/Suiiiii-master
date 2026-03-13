namespace SIRS_API.DTO.Dashboard
{
    public class DashboardStatDto
    {
        public string Label { get; set; } = string.Empty;
        public int Value { get; set; }
        public double Trend { get; set; }
        public string TrendClass { get; set; } = string.Empty;
    }

    public class LatestReportDto
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime Time { get; set; }
    }

    public class DashboardNotificationDto
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public DateTime Time { get; set; }
        public string Icon { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
    }

    public class RecentActivityDto
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public DateTime Time { get; set; }
        public string Bg { get; set; } = string.Empty;
        public string IconCol { get; set; } = string.Empty;
    }

    public class IncidentLocationDto
    {
        public int Id { get; set; }
        public double Lat { get; set; }
        public double Lng { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
    }
}

