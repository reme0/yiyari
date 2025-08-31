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
    public partial class ClientData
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

        protected IEnumerable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum> clientData;

        protected RadzenDataGrid<GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum> grid0;

        protected string search = "";

        [Inject]
        protected SecurityService Security { get; set; }

        protected async Task Search(ChangeEventArgs args)
        {
            search = $"{args.Value}";

            await grid0.GoToPage(0);

            clientData = await TuboLogicDBAService.GetClientData(new Query { Filter = $@"i => i.CalculatedPercentage.Contains(@0) || i.DisplayPercentage.Contains(@0)", FilterParameters = new object[] { search }, Expand = "Client,PvcType" });
        }
        protected override async Task OnInitializedAsync()
        {
            clientData = await TuboLogicDBAService.GetClientData(new Query { Filter = $@"i => i.CalculatedPercentage.Contains(@0) || i.DisplayPercentage.Contains(@0)", FilterParameters = new object[] { search }, Expand = "Client,PvcType" });
        }

        protected async Task AddButtonClick(MouseEventArgs args)
        {
            await DialogService.OpenAsync<AddClientDatum>("Add ClientDatum", null);
            await grid0.Reload();
        }

        protected async Task EditRow(DataGridRowMouseEventArgs<GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum> args)
        {
            await DialogService.OpenAsync<EditClientDatum>("Edit ClientDatum", new Dictionary<string, object> { {"DataId", args.Data.DataId} });
        }

        protected async Task GridDeleteButtonClick(MouseEventArgs args, GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum clientDatum)
        {
            try
            {
                if (await DialogService.Confirm("Are you sure you want to delete this record?") == true)
                {
                    var deleteResult = await TuboLogicDBAService.DeleteClientDatum(clientDatum.DataId);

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
                    Detail = $"Unable to delete ClientDatum"
                });
            }
        }

        protected async Task ExportClick(RadzenSplitButtonItem args)
        {
            if (args?.Value == "csv")
            {
                await TuboLogicDBAService.ExportClientDataToCSV(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter)? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "Client,PvcType",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "ClientData");
            }

            if (args == null || args.Value == "xlsx")
            {
                await TuboLogicDBAService.ExportClientDataToExcel(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter)? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "Client,PvcType",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "ClientData");
            }
        }
    }
}