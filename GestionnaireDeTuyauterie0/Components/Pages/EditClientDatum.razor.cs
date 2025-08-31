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
    public partial class EditClientDatum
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

        [Parameter]
        public int DataId { get; set; }

        protected override async Task OnInitializedAsync()
        {
            clientDatum = await TuboLogicDBAService.GetClientDatumByDataId(DataId);

            clientsForClientId = await TuboLogicDBAService.GetClients();

            pvcTypesForPvctypeId = await TuboLogicDBAService.GetPvcTypes();
        }
        protected bool errorVisible;
        protected GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum clientDatum;

        protected IEnumerable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client> clientsForClientId;

        protected IEnumerable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.PvcType> pvcTypesForPvctypeId;

        [Inject]
        protected SecurityService Security { get; set; }

        protected async Task FormSubmit()
        {
            try
            {
                await TuboLogicDBAService.UpdateClientDatum(DataId, clientDatum);
                DialogService.Close(clientDatum);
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