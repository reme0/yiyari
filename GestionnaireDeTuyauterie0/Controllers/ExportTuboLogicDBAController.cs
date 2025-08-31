using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

using GestionnaireDeTuyauterie.Data;

namespace GestionnaireDeTuyauterie.Controllers
{
    public partial class ExportTuboLogicDBAController : ExportController
    {
        private readonly TuboLogicDBAContext context;
        private readonly TuboLogicDBAService service;

        public ExportTuboLogicDBAController(TuboLogicDBAContext context, TuboLogicDBAService service)
        {
            this.service = service;
            this.context = context;
        }

        [HttpGet("/export/TuboLogicDBA/clientdata/csv")]
        [HttpGet("/export/TuboLogicDBA/clientdata/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportClientDataToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetClientData(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDBA/clientdata/excel")]
        [HttpGet("/export/TuboLogicDBA/clientdata/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportClientDataToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetClientData(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDBA/clientsummaries/csv")]
        [HttpGet("/export/TuboLogicDBA/clientsummaries/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportClientSummariesToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetClientSummaries(), Request.Query, true), fileName);
        }

        [HttpGet("/export/TuboLogicDBA/clientsummaries/excel")]
        [HttpGet("/export/TuboLogicDBA/clientsummaries/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportClientSummariesToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetClientSummaries(), Request.Query, true), fileName);
        }

        [HttpGet("/export/TuboLogicDBA/clients/csv")]
        [HttpGet("/export/TuboLogicDBA/clients/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportClientsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetClients(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDBA/clients/excel")]
        [HttpGet("/export/TuboLogicDBA/clients/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportClientsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetClients(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDBA/pvctypes/csv")]
        [HttpGet("/export/TuboLogicDBA/pvctypes/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPvcTypesToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetPvcTypes(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDBA/pvctypes/excel")]
        [HttpGet("/export/TuboLogicDBA/pvctypes/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPvcTypesToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetPvcTypes(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDBA/totalgenerals/csv")]
        [HttpGet("/export/TuboLogicDBA/totalgenerals/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportTotalGeneralsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetTotalGenerals(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDBA/totalgenerals/excel")]
        [HttpGet("/export/TuboLogicDBA/totalgenerals/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportTotalGeneralsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetTotalGenerals(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDBA/totals/csv")]
        [HttpGet("/export/TuboLogicDBA/totals/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportTotalsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetTotals(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDBA/totals/excel")]
        [HttpGet("/export/TuboLogicDBA/totals/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportTotalsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetTotals(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDBA/totalvilles/csv")]
        [HttpGet("/export/TuboLogicDBA/totalvilles/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportTotalVillesToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetTotalVilles(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDBA/totalvilles/excel")]
        [HttpGet("/export/TuboLogicDBA/totalvilles/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportTotalVillesToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetTotalVilles(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDBA/addclientdata/csv(ClientID={ClientID}, PVCTypeID={PVCTypeID}, QteCalcule={QteCalcule}, fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportAddClientDataToCSV(int? ClientID, int? PVCTypeID, int? QteCalcule, string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetAddClientData(ClientID, PVCTypeID, QteCalcule), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDBA/addclientdata/excel(ClientID={ClientID}, PVCTypeID={PVCTypeID}, QteCalcule={QteCalcule}, fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportAddClientDataToExcel(int? ClientID, int? PVCTypeID, int? QteCalcule, string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetAddClientData(ClientID, PVCTypeID, QteCalcule), Request.Query, false), fileName);
        }
    }
}
