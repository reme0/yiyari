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
    public partial class TuboLogicDBService
    {
        TuboLogicDBContext Context
        {
           get
           {
             return this.context;
           }
        }

        private readonly TuboLogicDBContext context;
        private readonly NavigationManager navigationManager;

        public TuboLogicDBService(TuboLogicDBContext context, NavigationManager navigationManager)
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
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/clientdata/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/clientdata/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportClientDataToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/clientdata/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/clientdata/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnClientDataRead(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum> items);

        public async Task<IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum>> GetClientData(Query query = null)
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

        partial void OnClientDatumGet(GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum item);
        partial void OnGetClientDatumByDataId(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum> items);


        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum> GetClientDatumByDataId(int dataid)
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

        partial void OnClientDatumCreated(GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum item);
        partial void OnAfterClientDatumCreated(GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum> CreateClientDatum(GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum clientdatum)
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

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum> CancelClientDatumChanges(GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnClientDatumUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum item);
        partial void OnAfterClientDatumUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum> UpdateClientDatum(int dataid, GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum clientdatum)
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

        partial void OnClientDatumDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum item);
        partial void OnAfterClientDatumDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum> DeleteClientDatum(int dataid)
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
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/clientsummaries/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/clientsummaries/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportClientSummariesToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/clientsummaries/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/clientsummaries/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnClientSummariesRead(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientSummary> items);

        public async Task<IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientSummary>> GetClientSummaries(Query query = null)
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
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/clients/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/clients/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportClientsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/clients/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/clients/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnClientsRead(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.Client> items);

        public async Task<IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.Client>> GetClients(Query query = null)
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

        partial void OnClientGet(GestionnaireDeTuyauterie.Models.TuboLogicDB.Client item);
        partial void OnGetClientByClientId(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.Client> items);


        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.Client> GetClientByClientId(int clientid)
        {
            var items = Context.Clients
                              .AsNoTracking()
                              .Where(i => i.ClientId == clientid);

 
            OnGetClientByClientId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnClientGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnClientCreated(GestionnaireDeTuyauterie.Models.TuboLogicDB.Client item);
        partial void OnAfterClientCreated(GestionnaireDeTuyauterie.Models.TuboLogicDB.Client item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.Client> CreateClient(GestionnaireDeTuyauterie.Models.TuboLogicDB.Client client)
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

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.Client> CancelClientChanges(GestionnaireDeTuyauterie.Models.TuboLogicDB.Client item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnClientUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDB.Client item);
        partial void OnAfterClientUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDB.Client item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.Client> UpdateClient(int clientid, GestionnaireDeTuyauterie.Models.TuboLogicDB.Client client)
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

        partial void OnClientDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDB.Client item);
        partial void OnAfterClientDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDB.Client item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.Client> DeleteClient(int clientid)
        {
            var itemToDelete = Context.Clients
                              .Where(i => i.ClientId == clientid)
                              .Include(i => i.ClientData)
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
    
        public async Task ExportOverallTotalsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/overalltotals/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/overalltotals/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportOverallTotalsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/overalltotals/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/overalltotals/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnOverallTotalsRead(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal> items);

        public async Task<IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal>> GetOverallTotals(Query query = null)
        {
            var items = Context.OverallTotals.AsQueryable();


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

            OnOverallTotalsRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnOverallTotalGet(GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal item);
        partial void OnGetOverallTotalByTotalId(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal> items);


        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal> GetOverallTotalByTotalId(int totalid)
        {
            var items = Context.OverallTotals
                              .AsNoTracking()
                              .Where(i => i.TotalId == totalid);

 
            OnGetOverallTotalByTotalId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnOverallTotalGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnOverallTotalCreated(GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal item);
        partial void OnAfterOverallTotalCreated(GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal> CreateOverallTotal(GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal overalltotal)
        {
            OnOverallTotalCreated(overalltotal);

            var existingItem = Context.OverallTotals
                              .Where(i => i.TotalId == overalltotal.TotalId)
                              .FirstOrDefault();

            if (existingItem != null)
            {
               throw new Exception("Item already available");
            }            

            try
            {
                Context.OverallTotals.Add(overalltotal);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(overalltotal).State = EntityState.Detached;
                throw;
            }

            OnAfterOverallTotalCreated(overalltotal);

            return overalltotal;
        }

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal> CancelOverallTotalChanges(GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnOverallTotalUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal item);
        partial void OnAfterOverallTotalUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal> UpdateOverallTotal(int totalid, GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal overalltotal)
        {
            OnOverallTotalUpdated(overalltotal);

            var itemToUpdate = Context.OverallTotals
                              .Where(i => i.TotalId == overalltotal.TotalId)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
               throw new Exception("Item no longer available");
            }
                
            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(overalltotal);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterOverallTotalUpdated(overalltotal);

            return overalltotal;
        }

        partial void OnOverallTotalDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal item);
        partial void OnAfterOverallTotalDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal> DeleteOverallTotal(int totalid)
        {
            var itemToDelete = Context.OverallTotals
                              .Where(i => i.TotalId == totalid)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
               throw new Exception("Item no longer available");
            }

            OnOverallTotalDeleted(itemToDelete);


            Context.OverallTotals.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterOverallTotalDeleted(itemToDelete);

            return itemToDelete;
        }
    
        public async Task ExportPvcTypesToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/pvctypes/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/pvctypes/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportPvcTypesToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/pvctypes/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/pvctypes/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnPvcTypesRead(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.PvcType> items);

        public async Task<IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.PvcType>> GetPvcTypes(Query query = null)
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

        partial void OnPvcTypeGet(GestionnaireDeTuyauterie.Models.TuboLogicDB.PvcType item);
        partial void OnGetPvcTypeByPvctypeId(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.PvcType> items);


        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.PvcType> GetPvcTypeByPvctypeId(int pvctypeid)
        {
            var items = Context.PvcTypes
                              .AsNoTracking()
                              .Where(i => i.PvctypeId == pvctypeid);

 
            OnGetPvcTypeByPvctypeId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnPvcTypeGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnPvcTypeCreated(GestionnaireDeTuyauterie.Models.TuboLogicDB.PvcType item);
        partial void OnAfterPvcTypeCreated(GestionnaireDeTuyauterie.Models.TuboLogicDB.PvcType item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.PvcType> CreatePvcType(GestionnaireDeTuyauterie.Models.TuboLogicDB.PvcType pvctype)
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

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.PvcType> CancelPvcTypeChanges(GestionnaireDeTuyauterie.Models.TuboLogicDB.PvcType item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnPvcTypeUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDB.PvcType item);
        partial void OnAfterPvcTypeUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDB.PvcType item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.PvcType> UpdatePvcType(int pvctypeid, GestionnaireDeTuyauterie.Models.TuboLogicDB.PvcType pvctype)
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

        partial void OnPvcTypeDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDB.PvcType item);
        partial void OnAfterPvcTypeDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDB.PvcType item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.PvcType> DeletePvcType(int pvctypeid)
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
    
        public async Task ExportSummaryTotalsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/summarytotals/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/summarytotals/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportSummaryTotalsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/summarytotals/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/summarytotals/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnSummaryTotalsRead(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal> items);

        public async Task<IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal>> GetSummaryTotals(Query query = null)
        {
            var items = Context.SummaryTotals.AsQueryable();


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

            OnSummaryTotalsRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnSummaryTotalGet(GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal item);
        partial void OnGetSummaryTotalBySummaryId(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal> items);


        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal> GetSummaryTotalBySummaryId(int summaryid)
        {
            var items = Context.SummaryTotals
                              .AsNoTracking()
                              .Where(i => i.SummaryId == summaryid);

 
            OnGetSummaryTotalBySummaryId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnSummaryTotalGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnSummaryTotalCreated(GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal item);
        partial void OnAfterSummaryTotalCreated(GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal> CreateSummaryTotal(GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal summarytotal)
        {
            OnSummaryTotalCreated(summarytotal);

            var existingItem = Context.SummaryTotals
                              .Where(i => i.SummaryId == summarytotal.SummaryId)
                              .FirstOrDefault();

            if (existingItem != null)
            {
               throw new Exception("Item already available");
            }            

            try
            {
                Context.SummaryTotals.Add(summarytotal);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(summarytotal).State = EntityState.Detached;
                throw;
            }

            OnAfterSummaryTotalCreated(summarytotal);

            return summarytotal;
        }

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal> CancelSummaryTotalChanges(GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnSummaryTotalUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal item);
        partial void OnAfterSummaryTotalUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal> UpdateSummaryTotal(int summaryid, GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal summarytotal)
        {
            OnSummaryTotalUpdated(summarytotal);

            var itemToUpdate = Context.SummaryTotals
                              .Where(i => i.SummaryId == summarytotal.SummaryId)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
               throw new Exception("Item no longer available");
            }
                
            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(summarytotal);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterSummaryTotalUpdated(summarytotal);

            return summarytotal;
        }

        partial void OnSummaryTotalDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal item);
        partial void OnAfterSummaryTotalDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal> DeleteSummaryTotal(int summaryid)
        {
            var itemToDelete = Context.SummaryTotals
                              .Where(i => i.SummaryId == summaryid)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
               throw new Exception("Item no longer available");
            }

            OnSummaryTotalDeleted(itemToDelete);


            Context.SummaryTotals.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterSummaryTotalDeleted(itemToDelete);

            return itemToDelete;
        }
    
        public async Task ExportTotalParVillesToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/totalparvilles/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/totalparvilles/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportTotalParVillesToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/totalparvilles/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/totalparvilles/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnTotalParVillesRead(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille> items);

        public async Task<IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille>> GetTotalParVilles(Query query = null)
        {
            var items = Context.TotalParVilles.AsQueryable();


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

            OnTotalParVillesRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnTotalParVilleGet(GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille item);
        partial void OnGetTotalParVilleByVilleId(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille> items);


        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille> GetTotalParVilleByVilleId(int villeid)
        {
            var items = Context.TotalParVilles
                              .AsNoTracking()
                              .Where(i => i.VilleId == villeid);

 
            OnGetTotalParVilleByVilleId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnTotalParVilleGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnTotalParVilleCreated(GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille item);
        partial void OnAfterTotalParVilleCreated(GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille> CreateTotalParVille(GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille totalparville)
        {
            OnTotalParVilleCreated(totalparville);

            var existingItem = Context.TotalParVilles
                              .Where(i => i.VilleId == totalparville.VilleId)
                              .FirstOrDefault();

            if (existingItem != null)
            {
               throw new Exception("Item already available");
            }            

            try
            {
                Context.TotalParVilles.Add(totalparville);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(totalparville).State = EntityState.Detached;
                throw;
            }

            OnAfterTotalParVilleCreated(totalparville);

            return totalparville;
        }

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille> CancelTotalParVilleChanges(GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnTotalParVilleUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille item);
        partial void OnAfterTotalParVilleUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille> UpdateTotalParVille(int villeid, GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille totalparville)
        {
            OnTotalParVilleUpdated(totalparville);

            var itemToUpdate = Context.TotalParVilles
                              .Where(i => i.VilleId == totalparville.VilleId)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
               throw new Exception("Item no longer available");
            }
                
            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(totalparville);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterTotalParVilleUpdated(totalparville);

            return totalparville;
        }

        partial void OnTotalParVilleDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille item);
        partial void OnAfterTotalParVilleDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille> DeleteTotalParVille(int villeid)
        {
            var itemToDelete = Context.TotalParVilles
                              .Where(i => i.VilleId == villeid)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
               throw new Exception("Item no longer available");
            }

            OnTotalParVilleDeleted(itemToDelete);


            Context.TotalParVilles.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterTotalParVilleDeleted(itemToDelete);

            return itemToDelete;
        }
    
        public async Task ExportTotalsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/totals/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/totals/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportTotalsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/totals/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/totals/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnTotalsRead(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.Total> items);

        public async Task<IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.Total>> GetTotals(Query query = null)
        {
            var items = Context.Totals.AsQueryable();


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

        partial void OnTotalGet(GestionnaireDeTuyauterie.Models.TuboLogicDB.Total item);
        partial void OnGetTotalByClientId(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.Total> items);


        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.Total> GetTotalByClientId(int clientid)
        {
            var items = Context.Totals
                              .AsNoTracking()
                              .Where(i => i.ClientId == clientid);

 
            OnGetTotalByClientId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnTotalGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnTotalCreated(GestionnaireDeTuyauterie.Models.TuboLogicDB.Total item);
        partial void OnAfterTotalCreated(GestionnaireDeTuyauterie.Models.TuboLogicDB.Total item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.Total> CreateTotal(GestionnaireDeTuyauterie.Models.TuboLogicDB.Total total)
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

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.Total> CancelTotalChanges(GestionnaireDeTuyauterie.Models.TuboLogicDB.Total item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnTotalUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDB.Total item);
        partial void OnAfterTotalUpdated(GestionnaireDeTuyauterie.Models.TuboLogicDB.Total item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.Total> UpdateTotal(int clientid, GestionnaireDeTuyauterie.Models.TuboLogicDB.Total total)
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

        partial void OnTotalDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDB.Total item);
        partial void OnAfterTotalDeleted(GestionnaireDeTuyauterie.Models.TuboLogicDB.Total item);

        public async Task<GestionnaireDeTuyauterie.Models.TuboLogicDB.Total> DeleteTotal(int clientid)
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
    
        public async Task ExportTotalsWithDesignationsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/totalswithdesignations/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/totalswithdesignations/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportTotalsWithDesignationsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/totalswithdesignations/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/totalswithdesignations/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnTotalsWithDesignationsRead(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalsWithDesignation> items);

        public async Task<IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalsWithDesignation>> GetTotalsWithDesignations(Query query = null)
        {
            var items = Context.TotalsWithDesignations.AsQueryable();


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

            OnTotalsWithDesignationsRead(ref items);

            return await Task.FromResult(items);
        }

      public async Task ExportAddClientDataToExcel(int? ClientID, int? PVCTypeID, int? QteCalcule, Query query = null, string fileName = null)
      {
          navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/addclientdata/excel(ClientID={ClientID}, PVCTypeID={PVCTypeID}, QteCalcule={QteCalcule}, fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/addclientdata/excel(ClientID={ClientID}, PVCTypeID={PVCTypeID}, QteCalcule={QteCalcule}, fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
      }

      public async Task ExportAddClientDataToCSV(int? ClientID, int? PVCTypeID, int? QteCalcule, Query query = null, string fileName = null)
      {
          navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/addclientdata/csv(ClientID={ClientID}, PVCTypeID={PVCTypeID}, QteCalcule={QteCalcule}, fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/addclientdata/csv(ClientID={ClientID}, PVCTypeID={PVCTypeID}, QteCalcule={QteCalcule}, fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
      }

      public async Task<IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.AddClientDatum>> GetAddClientData(int? ClientID, int? PVCTypeID, int? QteCalcule, Query query = null)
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

      partial void OnAddClientDataInvoke(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.AddClientDatum> items);  

      public async Task ExportGetRapportTotauxesToExcel(Query query = null, string fileName = null)
      {
          navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/getrapporttotauxes/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/getrapporttotauxes/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
      }

      public async Task ExportGetRapportTotauxesToCSV(Query query = null, string fileName = null)
      {
          navigationManager.NavigateTo(query != null ? query.ToUrl($"export/tubologicdb/getrapporttotauxes/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/tubologicdb/getrapporttotauxes/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
      }

      public async Task<IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.GetRapportTotaux>> GetGetRapportTotauxes(Query query = null)
      {
          OnGetRapportTotauxesDefaultParams();

          var items = Context.GetRapportTotauxes.FromSqlInterpolated($"EXEC [dbo].[GetRapportTotaux] ").ToList().AsQueryable();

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
          
          OnGetRapportTotauxesInvoke(ref items);

          return await Task.FromResult(items);
      }

      partial void OnGetRapportTotauxesDefaultParams();

      partial void OnGetRapportTotauxesInvoke(ref IQueryable<GestionnaireDeTuyauterie.Models.TuboLogicDB.GetRapportTotaux> items);  
    }
}