using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using GestionnaireDeTuyauterie.Models.TuboLogicDBA;

namespace GestionnaireDeTuyauterie.Data
{
    public partial class TuboLogicDBAContext : DbContext
    {
        public TuboLogicDBAContext()
        {
        }

        public TuboLogicDBAContext(DbContextOptions<TuboLogicDBAContext> options) : base(options)
        {
        }

        partial void OnModelBuilding(ModelBuilder builder);

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDBA.AddClientDatum>().HasNoKey();

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientSummary>().HasNoKey();

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDBA.TotalGeneral>().HasNoKey();

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDBA.TotalVille>().HasNoKey();

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum>()
              .HasOne(i => i.Client)
              .WithMany(i => i.ClientData)
              .HasForeignKey(i => i.ClientId)
              .HasPrincipalKey(i => i.ClientId);

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum>()
              .HasOne(i => i.PvcType)
              .WithMany(i => i.ClientData)
              .HasForeignKey(i => i.PvctypeId)
              .HasPrincipalKey(i => i.PvctypeId);

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total>()
              .HasOne(i => i.Client)
              .WithMany(i => i.Totals)
              .HasForeignKey(i => i.ClientId)
              .HasPrincipalKey(i => i.ClientId);

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum>()
              .Property(p => p.CalculatedPercentage)
              .HasComputedColumnSql(@"(case when [QteCalcule]=(0) then '0.%' else CONVERT([varchar](10),CONVERT([int],round((CONVERT([decimal](10,2),[QteDevis]-[QteCalcule])/nullif([QteCalcule],(0)))*(100),(0))))+'%' end)")
              .ValueGeneratedOnAddOrUpdate()
              .Metadata.SetBeforeSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum>()
              .Property(p => p.DisplayPercentage)
              .HasComputedColumnSql(@"(case when [QteCalcule]=(0) then '0%' else CONVERT([varchar](20),round((CONVERT([decimal](10,2),[QteDevis]-[QteCalcule])/nullif([QteCalcule],(0)))*(100),(0)))+'%' end)")
              .ValueGeneratedOnAddOrUpdate()
              .Metadata.SetBeforeSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);
            this.OnModelBuilding(builder);
        }

        public DbSet<GestionnaireDeTuyauterie.Models.TuboLogicDBA.AddClientDatum> AddClientData { get; set; }

        public DbSet<GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientDatum> ClientData { get; set; }

        public DbSet<GestionnaireDeTuyauterie.Models.TuboLogicDBA.ClientSummary> ClientSummaries { get; set; }

        public DbSet<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Client> Clients { get; set; }

        public DbSet<GestionnaireDeTuyauterie.Models.TuboLogicDBA.PvcType> PvcTypes { get; set; }

        public DbSet<GestionnaireDeTuyauterie.Models.TuboLogicDBA.TotalGeneral> TotalGenerals { get; set; }

        public DbSet<GestionnaireDeTuyauterie.Models.TuboLogicDBA.Total> Totals { get; set; }

        public DbSet<GestionnaireDeTuyauterie.Models.TuboLogicDBA.TotalVille> TotalVilles { get; set; }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Conventions.Add(_ => new BlankTriggerAddingConvention());
        }
    }
}