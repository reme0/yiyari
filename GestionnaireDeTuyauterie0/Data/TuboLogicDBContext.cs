using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using GestionnaireDeTuyauterie.Models.TuboLogicDB;

namespace GestionnaireDeTuyauterie.Data
{
    public partial class TuboLogicDBContext : DbContext
    {
        public TuboLogicDBContext()
        {
        }

        public TuboLogicDBContext(DbContextOptions<TuboLogicDBContext> options) : base(options)
        {
        }

        partial void OnModelBuilding(ModelBuilder builder);

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDB.AddClientDatum>().HasNoKey();

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientSummary>().HasNoKey();

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDB.GetRapportTotaux>().HasNoKey();

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalsWithDesignation>().HasNoKey();

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum>()
              .HasOne(i => i.Client)
              .WithMany(i => i.ClientData)
              .HasForeignKey(i => i.ClientId)
              .HasPrincipalKey(i => i.ClientId);

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum>()
              .HasOne(i => i.PvcType)
              .WithMany(i => i.ClientData)
              .HasForeignKey(i => i.PvctypeId)
              .HasPrincipalKey(i => i.PvctypeId);

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal>()
              .Property(p => p.DateCalcul)
              .HasDefaultValueSql(@"(getdate())");

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal>()
              .Property(p => p.DateCalcul)
              .HasDefaultValueSql(@"(getdate())");

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille>()
              .Property(p => p.DateCalcul)
              .HasDefaultValueSql(@"(getdate())");

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum>()
              .Property(p => p.CalculatedPercentage)
              .HasComputedColumnSql(@"(case when [QteCalcule]=(0) then '0%' else CONVERT([varchar](10),CONVERT([int],round((CONVERT([decimal](10,2),[QteDevis]-[QteCalcule])/nullif([QteCalcule],(0)))*(100),(0))))+'%' end)")
              .ValueGeneratedOnAddOrUpdate()
              .Metadata.SetBeforeSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum>()
              .Property(p => p.DisplayPercentage)
              .HasComputedColumnSql(@"(case when [QteCalcule]=(0) then '0%' else CONVERT([varchar](20),round((CONVERT([decimal](10,2),[QteDevis]-[QteCalcule])/nullif([QteCalcule],(0)))*(100),(0)))+'%' end)")
              .ValueGeneratedOnAddOrUpdate()
              .Metadata.SetBeforeSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDB.GetRapportTotaux>()
              .Property(p => p.DateCalcul)
              .HasColumnType("datetime");

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal>()
              .Property(p => p.DateCalcul)
              .HasColumnType("datetime");

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal>()
              .Property(p => p.DateCalcul)
              .HasColumnType("datetime");

            builder.Entity<GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille>()
              .Property(p => p.DateCalcul)
              .HasColumnType("datetime");
            this.OnModelBuilding(builder);
        }

        public DbSet<GestionnaireDeTuyauterie.Models.TuboLogicDB.AddClientDatum> AddClientData { get; set; }

        public DbSet<GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientDatum> ClientData { get; set; }

        public DbSet<GestionnaireDeTuyauterie.Models.TuboLogicDB.ClientSummary> ClientSummaries { get; set; }

        public DbSet<GestionnaireDeTuyauterie.Models.TuboLogicDB.Client> Clients { get; set; }

        public DbSet<GestionnaireDeTuyauterie.Models.TuboLogicDB.GetRapportTotaux> GetRapportTotauxes { get; set; }

        public DbSet<GestionnaireDeTuyauterie.Models.TuboLogicDB.OverallTotal> OverallTotals { get; set; }

        public DbSet<GestionnaireDeTuyauterie.Models.TuboLogicDB.PvcType> PvcTypes { get; set; }

        public DbSet<GestionnaireDeTuyauterie.Models.TuboLogicDB.SummaryTotal> SummaryTotals { get; set; }

        public DbSet<GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalParVille> TotalParVilles { get; set; }

        public DbSet<GestionnaireDeTuyauterie.Models.TuboLogicDB.Total> Totals { get; set; }

        public DbSet<GestionnaireDeTuyauterie.Models.TuboLogicDB.TotalsWithDesignation> TotalsWithDesignations { get; set; }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Conventions.Add(_ => new BlankTriggerAddingConvention());
        }
    }
}