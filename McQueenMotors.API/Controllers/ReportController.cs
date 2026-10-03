using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


namespace McQueenMotors.API.Controllers;


[Authorize]

[ApiController]

[Route("api/[controller]")]
public class ReportController : ControllerBase
{

    private readonly IReportService _reportService;

    private readonly IReportPdfService _reportPdfService;


    public ReportController(

        IReportService reportService,

        IReportPdfService reportPdfService)

    {

        _reportService = reportService;

        _reportPdfService = reportPdfService;

    }


    [HttpGet]

    public async Task<ActionResult<ReportDto>> GetReport(

        DateTime fromDate,

        DateTime toDate)

    {

        if (fromDate.Date > toDate.Date)

        {

            return BadRequest("Fra-dato må ikke være efter til-dato.");

        }


        var report = await _reportService.GetReportAsync(

            fromDate,

            toDate);


        return Ok(report);

    }


    [HttpGet("pdf")]

    public async Task<IActionResult> DownloadPdf(

        DateTime fromDate,

        DateTime toDate)

    {

        if (fromDate.Date > toDate.Date)

        {

            return BadRequest("Fra-dato må ikke være efter til-dato.");

        }


        var report = await _reportService.GetReportAsync(

            fromDate,

            toDate);


        var pdf = _reportPdfService.GeneratePdf(report);


        var fileName =

            $"McQueenMotors_Salgsrapport_" +

            $"{fromDate:yyyy-MM-dd}_" +

            $"{toDate:yyyy-MM-dd}.pdf";


        return File(

            pdf,

            "application/pdf",

            fileName);

    }

}