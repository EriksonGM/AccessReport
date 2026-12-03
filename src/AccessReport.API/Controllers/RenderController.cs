using DocxTemplater;
using Microsoft.AspNetCore.Mvc;

namespace AccessReport.API.Controllers;

[ApiController]
public class RenderController : Controller
{
    [HttpPost("/render")]
    public IActionResult Resume([FromBody] ResumeViewModel model)
    {
        const string contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
        var path = Path.Combine(AppContext.BaseDirectory, "Templates", "resume.docx");

        using var template = DocxTemplate.Open(path);
        template.BindModel("ds", model);

        using var document = new MemoryStream();
        template.Save(document);
        return File(document.ToArray(), contentType, $"{model.Process.Code}.docx");
    }
}

public class ResumeViewModel
{
    public ProcessData Process { get; set; }
    public CompanyData Company { get; set; }
    public List<PersonData> People { get; set; } = [];
    public List<VehicleData> Vehicles { get; set; } = [];
}

public class ProcessData
{
    public string Code { get; set; }
    public string CreatedAt { get; set; }
    public string ProcessType { get; set; }
    public string PO { get; set; } = "";
    public string Obs { get; set; } = "";
}

public class CompanyData
{
    public string Name { get; set; }
    public string Number { get; set; }
    public string Nif { get; set; }
    public string Address { get; set; }
}

public class PersonData
{
    public string Name { get; set; }
    public string? PN { get; set; }
    public string? DocType { get; set; }
    public string? DocNumber { get; set; }
}

public class VehicleData
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public string Year { get; set; }
    public string LicencePlate { get; set; }
    public string? PN { get; set; }
}
