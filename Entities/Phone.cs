namespace TerminalDirectory.Entities;

public class Phone
{
    public int Id { get; set; }
    public int OfficeId { get; set; }
    public string PhoneNumber { get; set; } = default!;
    public string? Additional { get; set; }
    public Office Office { get; set; } = default!;
}
