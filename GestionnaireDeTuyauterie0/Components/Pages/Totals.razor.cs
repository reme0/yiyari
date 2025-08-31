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
    public partial class Totals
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
        public TuboLogicDBAService TuboLogicDBAService { get; set; }

        protected IEnumerable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total> totals;

        protected RadzenDataGrid<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total> grid0;

        protected string search = "";

        [Inject]
        protected SecurityService Security { get; set; }

        protected async Task Search(ChangeEventArgs args)
        {
            search = $"{args.Value}";

            await grid0.GoToPage(0);

            totals = await TuboLogicDBAService.GetTotals(new Query { Expand = "Client" });
        }
        protected override async Task OnInitializedAsync()
        {
            totals = await TuboLogicDBAService.GetTotals(new Query { Expand = "Client" });
        }

        protected async Task AddButtonClick(MouseEventArgs args)
        {
            await DialogService.OpenAsync<AddTotal>("Add Total", null);
            await grid0.Reload();
        }

        protected async Task EditRow(DataGridRowMouseEventArgs<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total> args)
        {
            await DialogService.OpenAsync<EditTotal>("Edit Total", new Dictionary<string, object> { {"ClientId", args.Data.ClientId} });
        }

        protected async Task GridDeleteButtonClick(MouseEventArgs args, GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total total)
        {
            try
            {
                if (await DialogService.Confirm("Are you sure you want to delete this record?") == true)
                {
                    var deleteResult = await TuboLogicDBAService.DeleteTotal(total.ClientId);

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
                    Detail = $"Unable to delete Total"
                });
            }
        }

        protected async Task ExportClick(RadzenSplitButtonItem args)
        {
            if (args?.Value == "csv")
            {
                await TuboLogicDBAService.ExportTotalsToCSV(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter)? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "Client",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "Totals");
            }

            if (args == null || args.Value == "xlsx")
            {
                await TuboLogicDBAService.ExportTotalsToExcel(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter)? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "Client",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "Totals");
            }
        }
    }
}