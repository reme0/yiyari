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
    public partial class EditSummaryTotal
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

        [Parameter]
        public int SummaryId { get; set; }

        protected override async Task OnInitializedAsync()
        {
            summaryTotal = await TuboLogicDBService.GetSummaryTotalBySummaryId(SummaryId);
        }
        protected bool errorVisible;
        protected GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal summaryTotal;

        [Inject]
        protected SecurityService Security { get; set; }

        protected async Task FormSubmit()
        {
            try
            {
                await TuboLogicDBService.UpdateSummaryTotal(SummaryId, summaryTotal);
                DialogService.Close(summaryTotal);
            }
            catch (Exception ex)
            {
                errorVisible = true;
            }
        }

        protected async Task CancelButtonClick(MouseEventArgs args)
        {
            DialogService.Close(null);
        }
    }
}