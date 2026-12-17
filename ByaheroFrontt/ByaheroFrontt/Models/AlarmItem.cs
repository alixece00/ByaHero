namespace ByaheroFrontt.Models;

public class AlarmItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Subtitle { get; set; } = "";
    public bool IsOn { get; set; }
    public bool IsActive { get; set; }          // the "Heading to..." card
    public string Distance { get; set; } = "";
    public string ArrivingIn { get; set; } = "";
    public string RingsWithin { get; set; } = "";
    public int ProgressPercent { get; set; }
}