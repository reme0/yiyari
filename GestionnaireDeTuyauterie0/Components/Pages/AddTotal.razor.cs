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
    public partial class AddTotal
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

        protected override async Task OnInitializedAsync()
        {
            total = new GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total();

            clientsForClientId = await TuboLogicDBAService.GetClients();
        }
        protected bool errorVisible;
        protected GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total total;

        protected IEnumerable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client> clientsForClientId;

        [Inject]
        protected SecurityService Security { get; set; }

        protected async Task FormSubmit()
        {
            try
            {
                await TuboLogicDBAService.CreateTotal(total);
                DialogService.Close(total);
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