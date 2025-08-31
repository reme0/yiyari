using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

using GestionnaireDeTuyauterie.Data;

namespace GestionnaireDeTuyauterie.Controllers
{
    public partial class ExportTuboLogicDBController : ExportController
    {
        private readonly TuboLogicDBContext context;
        private readonly TuboLogicDBService service;

        public ExportTuboLogicDBController(TuboLogicDBContext context, TuboLogicDBService service)
        {
            this.service = service;
            this.context = context;
        }

        [HttpGet("/export/TuboLogicDB/clientdata/csv")]
        [HttpGet("/export/TuboLogicDB/clientdata/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportClientDataToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetClientData(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDB/clientdata/excel")]
        [HttpGet("/export/TuboLogicDB/clientdata/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportClientDataToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetClientData(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDB/clientsummaries/csv")]
        [HttpGet("/export/TuboLogicDB/clientsummaries/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportClientSummariesToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetClientSummaries(), Request.Query, true), fileName);
        }

        [HttpGet("/export/TuboLogicDB/clientsummaries/excel")]
        [HttpGet("/export/TuboLogicDB/clientsummaries/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportClientSummariesToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetClientSummaries(), Request.Query, true), fileName);
        }

        [HttpGet("/export/TuboLogicDB/clients/csv")]
        [HttpGet("/export/TuboLogicDB/clients/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportClientsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetClients(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDB/clients/excel")]
        [HttpGet("/export/TuboLogicDB/clients/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportClientsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetClients(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDB/overalltotals/csv")]
        [HttpGet("/export/TuboLogicDB/overalltotals/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportOverallTotalsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetOverallTotals(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDB/overalltotals/excel")]
        [HttpGet("/export/TuboLogicDB/overalltotals/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportOverallTotalsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetOverallTotals(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDB/pvctypes/csv")]
        [HttpGet("/export/TuboLogicDB/pvctypes/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPvcTypesToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetPvcTypes(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDB/pvctypes/excel")]
        [HttpGet("/export/TuboLogicDB/pvctypes/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPvcTypesToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetPvcTypes(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDB/summarytotals/csv")]
        [HttpGet("/export/TuboLogicDB/summarytotals/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportSummaryTotalsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetSummaryTotals(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDB/summarytotals/excel")]
        [HttpGet("/export/TuboLogicDB/summarytotals/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportSummaryTotalsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetSummaryTotals(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDB/totalparvilles/csv")]
        [HttpGet("/export/TuboLogicDB/totalparvilles/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportTotalParVillesToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetTotalParVilles(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDB/totalparvilles/excel")]
        [HttpGet("/export/TuboLogicDB/totalparvilles/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportTotalParVillesToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetTotalParVilles(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDB/totals/csv")]
        [HttpGet("/export/TuboLogicDB/totals/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportTotalsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetTotals(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDB/totals/excel")]
        [HttpGet("/export/TuboLogicDB/totals/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportTotalsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetTotals(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDB/totalswithdesignations/csv")]
        [HttpGet("/export/TuboLogicDB/totalswithdesignations/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportTotalsWithDesignationsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetTotalsWithDesignations(), Request.Query, true), fileName);
        }

        [HttpGet("/export/TuboLogicDB/totalswithdesignations/excel")]
        [HttpGet("/export/TuboLogicDB/totalswithdesignations/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportTotalsWithDesignationsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetTotalsWithDesignations(), Request.Query, true), fileName);
        }

        [HttpGet("/export/TuboLogicDB/addclientdata/csv(ClientID={ClientID}, PVCTypeID={PVCTypeID}, QteCalcule={QteCalcule}, fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportAddClientDataToCSV(int? ClientID, int? PVCTypeID, int? QteCalcule, string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetAddClientData(ClientID, PVCTypeID, QteCalcule), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDB/addclientdata/excel(ClientID={ClientID}, PVCTypeID={PVCTypeID}, QteCalcule={QteCalcule}, fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportAddClientDataToExcel(int? ClientID, int? PVCTypeID, int? QteCalcule, string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetAddClientData(ClientID, PVCTypeID, QteCalcule), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDB/getrapporttotauxes/csv(, fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportGetRapportTotauxesToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetGetRapportTotauxes(), Request.Query, false), fileName);
        }

        [HttpGet("/export/TuboLogicDB/getrapporttotauxes/excel(, fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportGetRapportTotauxesToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetGetRapportTotauxes(), Request.Query, false), fileName);
        }
    }
}
