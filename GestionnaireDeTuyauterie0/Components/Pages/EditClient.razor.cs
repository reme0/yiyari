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
    public partial class EditClient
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
        public int ClientId { get; set; }

        protected override async Task OnInitializedAsync()
        {
            client = await TuboLogicDBAService.GetClientByClientId(ClientId);
        }
        protected bool errorVisible;
        protected GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client client;

        [Inject]
        protected SecurityService Security { get; set; }

        protected async Task FormSubmit()
        {
            try
            {
                await TuboLogicDBAService.UpdateClient(ClientId, client);
                DialogService.Close(client);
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