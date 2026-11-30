using System;


namespace IKAMark.Utils.Aggregations.Core;


public class PrintTemplate
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Content { get; set; } = "";
    public PrinterConnectionType PrinterType { get; set; }
    public DateTime DateCreate { get; set; } = DateTime.Now;

    public string Apply(string code, string firstLine = "", string secondLine = "")
    {
        return Content
            .Replace("_code_", code ?? "")
            .Replace("_first_", firstLine ?? "")
            .Replace("_second_", secondLine ?? "")
            .Replace("_date_", DateTime.Now.ToString("dd.MM.yyyy"));
    }
}