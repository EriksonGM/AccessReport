using System.Net;
using System.Net.Http.Headers;
using DocxTemplater;
using Microsoft.AspNetCore.Mvc;

namespace AccessReport.API.Controllers;

[ApiController]
public class RenderController : Controller
{
    [HttpPost("/render")]
    public async Task<IActionResult> Resume([FromBody]ResumeViewModel vmodel, CancellationToken token = default)
    {
        var guid = Guid.NewGuid();
        
        var path = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "resume.docx");
        
        var template = DocxTemplate.Open(path);
        
        template.BindModel("ds", vmodel);
        
        //template.Save(guid.ToString());
        
        //return new OkObjectResult(guid);
        
        return File(template.AsStream(), "application/vnd.docx",$"{vmodel.Process.Code}.docx");
        
        //return new FileStreamResult(template.AsStream(), "application/vnd.ms-word");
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
    //public string PN { get; set; }
    public string Name { get; set; }
    //public string DocType { get; set; }
    //public string DocNumber { get; set; }
}

public class VehicleData
{
    //public string PN { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }
    public string Year { get; set; }
    public string LicencePlate { get; set; }
}