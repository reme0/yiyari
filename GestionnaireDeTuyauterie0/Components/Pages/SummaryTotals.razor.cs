using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Radzen.Blazor;

namespace GestionnaireDeTuyauterie.Components.Pages
{
    public partial class SummaryTotals
    {
        [Inject]
        protected IJSRuntime JSRuntime { get; set; }

        [Inject]
        protected NavigationManager NavigationManager { get; set; }

        [Inject]
        protected DialogService DialogService { get; set; }

        [Inject]
        protected TooltipService TooltipService { get; set; }

        [Inject]
        protected ContextMenuService ContextMenuService { get; set; }

        [Inject]
        protected NotificationService NotificationService { get; set; }

        [Inject]
        public TuboLogicDBService TuboLogicDBService { get; set; }

        protected IEnumerable<GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal> summaryTotals;

        protected RadzenDataGrid<GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal> grid0;

        protected string search = "";

        [Inject]
        protected SecurityService Security { get; set; }

        protected async Task Search(ChangeEventArgs args)
        {
            search = $"{args.Value}";

            await grid0.GoToPage(0);

            summaryTotals = await TuboLogicDBService.GetSummaryTotals(new Query { Filter = $@"i => i.Type.Contains(@0) || i.Ville.Contains(@0)", FilterParameters = new object[] { search } });
        }
        protected override async Task OnInitializedAsync()
        {
            summaryTotals = await TuboLogicDBService.GetSummaryTotals(new Query { Filter = $@"i => i.Type.Contains(@0) || i.Ville.Contains(@0)", FilterParameters = new object[] { search } });
        }

        protected async Task AddButtonClick(MouseEventArgs args)
        {
            await DialogService.OpenAsync<AddSummaryTotal>("Add SummaryTotal", null);
            await grid0.Reload();
        }

        protected async Task EditRow(DataGridRowMouseEventArgs<GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal> args)
        {
            await DialogService.OpenAsync<EditSummaryTotal>("Edit SummaryTotal", new Dictionary<string, object> { {"SummaryId", args.Data.SummaryId} });
        }

        protected async Task GridDeleteButtonClick(MouseEventArgs args, GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal summaryTotal)
        {
            try
            {
                if (await DialogService.Confirm("Are you sure you want to delete this record?") == true)
                {
                    var deleteResult = await TuboLogicDBService.DeleteSummaryTotal(summaryTotal.SummaryId);

                    if (deleteResult != null)
                    {
                        await grid0.Reload();
                    }
                }
            }
            catch (Exception ex)
            {
                NotificationService.Notify(new NotificationMessage
                {
                    Severity = NotificationSeverity.Error,
                    Summary = $"Error",
                    Detail = $"Unable to delete SummaryTotal"
                });
            }
        }

        protected async Task ExportClick(RadzenSplitButtonItem args)
        {
            if (args?.Value == "csv")
            {
                await TuboLogicDBService.ExportSummaryTotalsToCSV(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter)? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "SummaryTotals");
            }

            if (args == null || args.Value == "xlsx")
            {
                await TuboLogicDBService.ExportSummaryTotalsToExcel(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter)? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "SummaryTotals");
            }
        }
    }
}