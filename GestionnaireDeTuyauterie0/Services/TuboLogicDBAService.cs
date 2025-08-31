using System;
using System.Data;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Components;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Radzen;

using GestionnaireDeTuyauterie.Data;

namespace GestionnaireDeTuyauterie
{
    public partial class TuboLogicDBAService
    {
        TuboLogicDBAContext Context
        {
           get
           {
             return this.context;
           }
        }

        private readonly TuboLogicDBAContext context;
        private readonly NavigationManager navigationManager;

        public TuboLogicDBAService(TuboLogicDBAContext context, NavigationManager navigationManager)
        {
            this.context = context;
            this.navigationManager = navigationManager;
        }

        public void Reset() => Context.ChangeTracker.Entries().Where(e => e.Entity != null).ToList().ForEach(e => e.State = EntityState.Detached);

        public void ApplyQuery<T>(ref IQueryable<T> items, Query query = null)
        {
            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Filter))
                {
                    if (query.FilterParameters != null)
                    {
                        items = items.Where(query.Filter, query.FilterParameters);
                    }
                    else
                    {
                        items = items.Where(query.Filter);
                    }
                }

                if (!string.IsNullOrEmpty(query.OrderBy))
                {
                    items = items.OrderBy(query.OrderBy);
                }

                if (query.Skip.HasValue)
                {
                    items = items.Skip(query.Skip.Value);
                }

                if (query.Top.HasValue)
                {
                    items = items.Take(query.Top.Value);
                }
            }
        }


        public async Task ExportClientDataToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdba/clientdata/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdba/clientdata/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportClientDataToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdba/clientdata/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdba/clientdata/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnClientDataRead(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum> items);

        public async Task<IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum>> GetClientData(Query query = null)
        {
            var items = Context.ClientData.AsQueryable();

            items = items.Include(i => i.Client);
            items = items.Include(i => i.PvcType);

            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach(var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnClientDataRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnClientDatumGet(GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum item);
        partial void OnGetClientDatumByDataId(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum> items);


        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum> GetClientDatumByDataId(int dataid)
        {
            var items = Context.ClientData
                              .AsNoTracking()
                              .Where(i => i.DataId == dataid);

            items = items.Include(i => i.Client);
            items = items.Include(i => i.PvcType);
 
            OnGetClientDatumByDataId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnClientDatumGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnClientDatumCreated(GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum item);
        partial void OnAfterClientDatumCreated(GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum> CreateClientDatum(GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum clientdatum)
        {
            OnClientDatumCreated(clientdatum);

            var existingItem = Context.ClientData
                              .Where(i => i.DataId == clientdatum.DataId)
                              .FirstOrDefault();

            if (existingItem != null)
            {
               throw new Exception("Item already available");
            }            

            try
            {
                Context.ClientData.Add(clientdatum);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(clientdatum).State = EntityState.Detached;
                throw;
            }

            OnAfterClientDatumCreated(clientdatum);

            return clientdatum;
        }

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum> CancelClientDatumChanges(GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnClientDatumUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum item);
        partial void OnAfterClientDatumUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum> UpdateClientDatum(int dataid, GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum clientdatum)
        {
            OnClientDatumUpdated(clientdatum);

            var itemToUpdate = Context.ClientData
                              .Where(i => i.DataId == clientdatum.DataId)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
               throw new Exception("Item no longer available");
            }
                
            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(clientdatum);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterClientDatumUpdated(clientdatum);

            return clientdatum;
        }

        partial void OnClientDatumDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum item);
        partial void OnAfterClientDatumDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum> DeleteClientDatum(int dataid)
        {
            var itemToDelete = Context.ClientData
                              .Where(i => i.DataId == dataid)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
               throw new Exception("Item no longer available");
            }

            OnClientDatumDeleted(itemToDelete);


            Context.ClientData.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterClientDatumDeleted(itemToDelete);

            return itemToDelete;
        }
    
        public async Task ExportClientSummariesToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdba/clientsummaries/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdba/clientsummaries/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportClientSummariesToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdba/clientsummaries/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdba/clientsummaries/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnClientSummariesRead(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientSummary> items);

        public async Task<IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientSummary>> GetClientSummaries(Query query = null)
        {
            var items = Context.ClientSummaries.AsQueryable();


            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach(var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnClientSummariesRead(ref items);

            return await Task.FromResult(items);
        }

        public async Task ExportClientsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdba/clients/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdba/clients/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportClientsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdba/clients/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdba/clients/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnClientsRead(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client> items);

        public async Task<IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client>> GetClients(Query query = null)
        {
            var items = Context.Clients.AsQueryable();


            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach(var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnClientsRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnClientGet(GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client item);
        partial void OnGetClientByClientId(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client> items);


        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client> GetClientByClientId(int clientid)
        {
            var items = Context.Clients
                              .AsNoTracking()
                              .Where(i => i.ClientId == clientid);

 
            OnGetClientByClientId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnClientGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnClientCreated(GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client item);
        partial void OnAfterClientCreated(GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client> CreateClient(GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client client)
        {
            OnClientCreated(client);

            var existingItem = Context.Clients
                              .Where(i => i.ClientId == client.ClientId)
                              .FirstOrDefault();

            if (existingItem != null)
            {
               throw new Exception("Item already available");
            }            

            try
            {
                Context.Clients.Add(client);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(client).State = EntityState.Detached;
                throw;
            }

            OnAfterClientCreated(client);

            return client;
        }

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client> CancelClientChanges(GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnClientUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client item);
        partial void OnAfterClientUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client> UpdateClient(int clientid, GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client client)
        {
            OnClientUpdated(client);

            var itemToUpdate = Context.Clients
                              .Where(i => i.ClientId == client.ClientId)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
               throw new Exception("Item no longer available");
            }
                
            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(client);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterClientUpdated(client);

            return client;
        }

        partial void OnClientDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client item);
        partial void OnAfterClientDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client> DeleteClient(int clientid)
        {
            var itemToDelete = Context.Clients
                              .Where(i => i.ClientId == clientid)
                              .Include(i => i.ClientData)
                              .Include(i => i.Totals)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
               throw new Exception("Item no longer available");
            }

            OnClientDeleted(itemToDelete);


            Context.Clients.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterClientDeleted(itemToDelete);

            return itemToDelete;
        }
    
        public async Task ExportPvcTypesToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdba/pvctypes/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdba/pvctypes/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportPvcTypesToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdba/pvctypes/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdba/pvctypes/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnPvcTypesRead(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.PvcType> items);

        public async Task<IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.PvcType>> GetPvcTypes(Query query = null)
        {
            var items = Context.PvcTypes.AsQueryable();


            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach(var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnPvcTypesRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnPvcTypeGet(GestionnaireDeTuyauterie.Models.TuboLogicDBA.PvcType item);
        partial void OnGetPvcTypeByPvctypeId(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.PvcType> items);


        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDBA.PvcType> GetPvcTypeByPvctypeId(int pvctypeid)
        {
            var items = Context.PvcTypes
                              .AsNoTracking()
                              .Where(i => i.PvctypeId == pvctypeid);

 
            OnGetPvcTypeByPvctypeId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnPvcTypeGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnPvcTypeCreated(GestionnaireDeTuyauterie.Models.TuboLogicDBA.PvcType item);
        partial void OnAfterPvcTypeCreated(GestionnaireDeTuyauterie.Models.TuboLogicDBA.PvcType item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDBA.PvcType> CreatePvcType(GestionnaireDeTuyauterie.Models.TuboLogicDBA.PvcType pvctype)
        {
            OnPvcTypeCreated(pvctype);

            var existingItem = Context.PvcTypes
                              .Where(i => i.PvctypeId == pvctype.PvctypeId)
                              .FirstOrDefault();

            if (existingItem != null)
            {
               throw new Exception("Item already available");
            }            

            try
            {
                Context.PvcTypes.Add(pvctype);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(pvctype).State = EntityState.Detached;
                throw;
            }

            OnAfterPvcTypeCreated(pvctype);

            return pvctype;
        }

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDBA.PvcType> CancelPvcTypeChanges(GestionnaireDeTuyauterie.Models.TuboLogicDBA.PvcType item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnPvcTypeUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDBA.PvcType item);
        partial void OnAfterPvcTypeUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDBA.PvcType item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDBA.PvcType> UpdatePvcType(int pvctypeid, GestionnaireDeTuyauterie.Models.TuboLogicDBA.PvcType pvctype)
        {
            OnPvcTypeUpdated(pvctype);

            var itemToUpdate = Context.PvcTypes
                              .Where(i => i.PvctypeId == pvctype.PvctypeId)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
               throw new Exception("Item no longer available");
            }
                
            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(pvctype);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterPvcTypeUpdated(pvctype);

            return pvctype;
        }

        partial void OnPvcTypeDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDBA.PvcType item);
        partial void OnAfterPvcTypeDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDBA.PvcType item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDBA.PvcType> DeletePvcType(int pvctypeid)
        {
            var itemToDelete = Context.PvcTypes
                              .Where(i => i.PvctypeId == pvctypeid)
                              .Include(i => i.ClientData)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
               throw new Exception("Item no longer available");
            }

            OnPvcTypeDeleted(itemToDelete);


            Context.PvcTypes.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterPvcTypeDeleted(itemToDelete);

            return itemToDelete;
        }
    
        public async Task ExportTotalGeneralsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdba/totalgenerals/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdba/totalgenerals/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportTotalGeneralsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdba/totalgenerals/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdba/totalgenerals/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnTotalGeneralsRead(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.TotalGeneral> items);

        public async Task<IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.TotalGeneral>> GetTotalGenerals(Query query = null)
        {
            var items = Context.TotalGenerals.AsQueryable();


            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach(var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnTotalGeneralsRead(ref items);

            return await Task.FromResult(items);
        }

        public async Task ExportTotalsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdba/totals/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdba/totals/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportTotalsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdba/totals/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdba/totals/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnTotalsRead(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total> items);

        public async Task<IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total>> GetTotals(Query query = null)
        {
            var items = Context.Totals.AsQueryable();

            items = items.Include(i => i.Client);

            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach(var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnTotalsRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnTotalGet(GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total item);
        partial void OnGetTotalByClientId(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total> items);


        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total> GetTotalByClientId(int clientid)
        {
            var items = Context.Totals
                              .AsNoTracking()
                              .Where(i => i.ClientId == clientid);

            items = items.Include(i => i.Client);
 
            OnGetTotalByClientId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnTotalGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnTotalCreated(GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total item);
        partial void OnAfterTotalCreated(GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total> CreateTotal(GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total total)
        {
            OnTotalCreated(total);

            var existingItem = Context.Totals
                              .Where(i => i.ClientId == total.ClientId)
                              .FirstOrDefault();

            if (existingItem != null)
            {
               throw new Exception("Item already available");
            }            

            try
            {
                Context.Totals.Add(total);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(total).State = EntityState.Detached;
                throw;
            }

            OnAfterTotalCreated(total);

            return total;
        }

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total> CancelTotalChanges(GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnTotalUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total item);
        partial void OnAfterTotalUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total> UpdateTotal(int clientid, GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total total)
        {
            OnTotalUpdated(total);

            var itemToUpdate = Context.Totals
                              .Where(i => i.ClientId == total.ClientId)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
               throw new Exception("Item no longer available");
            }
                
            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(total);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterTotalUpdated(total);

            return total;
        }

        partial void OnTotalDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total item);
        partial void OnAfterTotalDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total> DeleteTotal(int clientid)
        {
            var itemToDelete = Context.Totals
                              .Where(i => i.ClientId == clientid)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
               throw new Exception("Item no longer available");
            }

            OnTotalDeleted(itemToDelete);


            Context.Totals.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterTotalDeleted(itemToDelete);

            return itemToDelete;
        }
    
        public async Task ExportTotalVillesToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdba/totalvilles/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdba/totalvilles/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportTotalVillesToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdba/totalvilles/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdba/totalvilles/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnTotalVillesRead(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.TotalVille> items);

        public async Task<IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.TotalVille>> GetTotalVilles(Query query = null)
        {
            var items = Context.TotalVilles.AsQueryable();


            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach(var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnTotalVillesRead(ref items);

            return await Task.FromResult(items);
        }

      public async Task ExportAddClientDataToExcel(int? ClientID, int? PVCTypeID, int? QteCalcule, Query query = null, string fileName = null)
      {
          navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdba/addclientdata/excel(ClientID={ClientID}, PVCTypeID={PVCTypeID}, QteCalcule={QteCalcule}, fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdba/addclientdata/excel(ClientID={ClientID}, PVCTypeID={PVCTypeID}, QteCalcule={QteCalcule}, fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
      }

      public async Task ExportAddClientDataToCSV(int? ClientID, int? PVCTypeID, int? QteCalcule, Query query = null, string fileName = null)
      {
          navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdba/addclientdata/csv(ClientID={ClientID}, PVCTypeID={PVCTypeID}, QteCalcule={QteCalcule}, fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdba/addclientdata/csv(ClientID={ClientID}, PVCTypeID={PVCTypeID}, QteCalcule={QteCalcule}, fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
      }

      public async Task<IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.AddClientDatum>> GetAddClientData(int? ClientID, int? PVCTypeID, int? QteCalcule, Query query = null)
      {
          OnAddClientDataDefaultParams(ref ClientID, ref PVCTypeID, ref QteCalcule);

          var items = Context.AddClientData.FromSqlInterpolated($"EXEC [dbo].[AddClientData] {ClientID}, {PVCTypeID}, {QteCalcule}").ToList().AsQueryable();

          if (query != null)
          {
              if (!string.IsNullOrEmpty(query.Expand))
              {
                  var propertiesToExpand = query.Expand.Split(',');
                  foreach(var p in propertiesToExpand)
                  {
                      items = items.Include(p.Trim());
                  }
              }

              ApplyQuery(ref items, query);
          }
          
          OnAddClientDataInvoke(ref items);

          return await Task.FromResult(items);
      }

      partial void OnAddClientDataDefaultParams(ref int? ClientID, ref int? PVCTypeID, ref int? QteCalcule);

      partial void OnAddClientDataInvoke(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDBA.AddClientDatum> items);  
    }
}