using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using McQueenMotors.Application.DTOs;

namespace McQueenMotors.Application.Interfaces;

public interface IReportService
{
    Task<ReportDto> GetReportAsync(DateTime fromDate, DateTime toDate);
}