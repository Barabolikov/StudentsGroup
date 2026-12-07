namespace StudentRecords.Models;

// Довідкова (пов'язана) сутність — академічна група
public class Group
{
    public int Id { get; set; }

    public string Code { get; set; } = "";

    public string Specialty { get; set; } = "";

    public int Course { get; set; }

    public string Curator { get; set; } = "";
}
