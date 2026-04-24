using Acme.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Infrastructure.Persistence
{



    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Ledger> Ledgers { get; set; }
        public DbSet<ProjectLedger> ProjectLedgers { get; set; }
        public DbSet<LedgerGroup> LedgerGroup { get; set; }
        public DbSet<InstiPreference> InstiPreferences { get; set; }
        public DbSet<ProjectCategory> ProjectCategories { get; set; }
        public DbSet<ProjectCatogoryITRgroup> ProjectCatogoryITRgroup { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("user_info");

                entity.HasKey(e => e.UserId);

                entity.Property(e => e.UserId).HasColumnName("USER_ID");
                entity.Property(e => e.FirstName).HasColumnName("FIRSTNAME");
                entity.Property(e => e.LastName).HasColumnName("LASTNAME");
                entity.Property(e => e.UserName).HasColumnName("USER_NAME");
                entity.Property(e => e.Password).HasColumnName("PASSWORD");
                entity.Property(e => e.Name).HasColumnName("NAME");
                entity.Property(e => e.Gender).HasColumnName("GENDER");
                entity.Property(e => e.Address).HasColumnName("ADDRESS");
                entity.Property(e => e.ContactNo).HasColumnName("CONTACT_NO");
                entity.Property(e => e.EmailId).HasColumnName("EMAIL_ID");
                entity.Property(e => e.UserPhoto).HasColumnName("USER_PHOTO");
                entity.Property(e => e.RoleId).HasColumnName("ROLE_ID");
                entity.Property(e => e.Status).HasColumnName("STATUS");
                entity.Property(e => e.CreatedBy).HasColumnName("CREATED_BY");
                entity.Property(e => e.CreatedOn).HasColumnName("CREATED_ON");
                entity.Property(e => e.ModifiedBy).HasColumnName("MODIFIED_BY");
                entity.Property(e => e.ModifiedOn).HasColumnName("MODIFIED_ON");
                entity.Property(e => e.Notes).HasColumnName("NOTES");
            });

            modelBuilder.Entity<Project>(entity =>
            {
                entity.ToTable("master_project");

                entity.HasKey(e => e.ProjectId);

                entity.Property(e => e.ProjectId).HasColumnName("PROJECT_ID");
                entity.Property(e => e.ProjectCode).HasColumnName("PROJECT_CODE");
                entity.Property(e => e.ProjectName).HasColumnName("PROJECT");
                entity.Property(e => e.DisplayProject).HasColumnName("DISPLAY_PROJECT");
                entity.Property(e => e.DivisionId).HasColumnName("DIVISION_ID");
                entity.Property(e => e.AccountDate).HasColumnName("ACCOUNT_DATE");
                entity.Property(e => e.DateStarted).HasColumnName("DATE_STARTED");
                entity.Property(e => e.DateClosed).HasColumnName("DATE_CLOSED");
                entity.Property(e => e.ClosedBy).HasColumnName("CLOSED_BY");
                entity.Property(e => e.Description).HasColumnName("DESCRIPTION");
                entity.Property(e => e.Notes).HasColumnName("NOTES");
                entity.Property(e => e.ProjectCategoryId).HasColumnName("PROJECT_CATEGORY_ID");
                entity.Property(e => e.DeleteFlag).HasColumnName("DELETE_FLAG");
                entity.Property(e => e.CustomerId).HasColumnName("CUSTOMERID");
                entity.Property(e => e.ContributionId).HasColumnName("CONTRIBUTION_ID");
            });

            modelBuilder.Entity<Ledger>(entity =>
            {
                entity.ToTable("master_ledger");

                entity.HasKey(e => e.LedgerId);

                entity.Property(e => e.LedgerId).HasColumnName("LEDGER_ID");
                entity.Property(e => e.LedgerCode).HasColumnName("LEDGER_CODE");
                entity.Property(e => e.LedgerName).HasColumnName("LEDGER_NAME");
                entity.Property(e => e.DisplayLedgerName).HasColumnName("DISPLAY_LEDGER_NAME");
                entity.Property(e => e.GroupId).HasColumnName("GROUP_ID");
                entity.Property(e => e.LedgerType).HasColumnName("LEDGER_TYPE");
                entity.Property(e => e.LedgerSubType).HasColumnName("LEDGER_SUB_TYPE");
                entity.Property(e => e.FdInvestmentTypeId).HasColumnName("FD_INVESTMENT_TYPE_ID");
                entity.Property(e => e.BankAccountId).HasColumnName("BANK_ACCOUNT_ID");
                entity.Property(e => e.CurCountryId).HasColumnName("CUR_COUNTRY_ID");
                entity.Property(e => e.OpExchangeRate).HasColumnName("OP_EXCHANGE_RATE");
                entity.Property(e => e.IsCostCenter).HasColumnName("IS_COST_CENTER");
                entity.Property(e => e.IsTdsLedger).HasColumnName("IS_TDS_LEDGER");
                entity.Property(e => e.Notes).HasColumnName("NOTES");
                entity.Property(e => e.IsBankInterestLedger).HasColumnName("IS_BANK_INTEREST_LEDGER");
                entity.Property(e => e.IsBankFdPenaltyLedger).HasColumnName("IS_BANK_FD_PENALTY_LEDGER");
                entity.Property(e => e.IsBankSbInterestLedger).HasColumnName("IS_BANK_SB_INTEREST_LEDGER");
                entity.Property(e => e.IsBankCommissionLedger).HasColumnName("IS_BANK_COMMISSION_LEDGER");
                entity.Property(e => e.SortId).HasColumnName("SORT_ID");
                entity.Property(e => e.Status).HasColumnName("STATUS");
                entity.Property(e => e.AccessFlag).HasColumnName("ACCESS_FLAG");
                entity.Property(e => e.DateClosed).HasColumnName("DATE_CLOSED");
                entity.Property(e => e.ClosedBy).HasColumnName("CLOSED_BY");
                entity.Property(e => e.IsBranchLedger).HasColumnName("IS_BRANCH_LEDGER");
                entity.Property(e => e.IsInkindLedger).HasColumnName("IS_INKIND_LEDGER");
                entity.Property(e => e.IsDepreciationLedger).HasColumnName("IS_DEPRECIATION_LEDGER");
                entity.Property(e => e.IsAssetGainLedger).HasColumnName("IS_ASSET_GAIN_LEDGER");
                entity.Property(e => e.IsAssetLossLedger).HasColumnName("IS_ASSET_LOSS_LEDGER");
                entity.Property(e => e.IsDisposalLedger).HasColumnName("IS_DISPOSAL_LEDGER");
                entity.Property(e => e.IsSubsidyLedger).HasColumnName("IS_SUBSIDY_LEDGER");
                entity.Property(e => e.IsGstLedgers).HasColumnName("IS_GST_LEDGERS");
                entity.Property(e => e.GstServiceType).HasColumnName("GST_SERVICE_TYPE");
                entity.Property(e => e.GstHsnSacCode).HasColumnName("GST_HSN_SAC_CODE");
                entity.Property(e => e.BudgetGroupId).HasColumnName("BUDGET_GROUP_ID");
                entity.Property(e => e.BudgetSubGroupId).HasColumnName("BUDGET_SUB_GROUP_ID");
            });

            modelBuilder.Entity<ProjectLedger>(entity =>
            {
                entity.ToTable("project_ledger");

                entity.HasKey(e => new { e.ProjectId, e.LedgerId });

                entity.Property(e => e.ProjectId).HasColumnName("PROJECT_ID");
                entity.Property(e => e.LedgerId).HasColumnName("LEDGER_ID");
            });

            modelBuilder.Entity<LedgerGroup>(entity =>
            {
                entity.ToTable("master_ledger_group");

                entity.HasKey(e => e.GroupId);

                entity.Property(e => e.GroupId).HasColumnName("GROUP_ID");
                entity.Property(e => e.GroupCode).HasColumnName("GROUP_CODE");
                entity.Property(e => e.LedgerGroups).HasColumnName("LEDGER_GROUP");
                entity.Property(e => e.DisplayLedgerGroup).HasColumnName("DISPLAY_LEDGER_GROUP");
                entity.Property(e => e.ParentGroupId).HasColumnName("PARENT_GROUP_ID");
                entity.Property(e => e.NatureId).HasColumnName("NATURE_ID");
                entity.Property(e => e.MainGroupId).HasColumnName("MAIN_GROUP_ID");
                entity.Property(e => e.ImageId).HasColumnName("IMAGE_ID");
                entity.Property(e => e.AccessFlag).HasColumnName("ACCESS_FLAG");
                entity.Property(e => e.SortOrder).HasColumnName("SORT_ORDER");
            });
            modelBuilder.Entity<InstiPreference>(entity =>
            {
                entity.ToTable("master_insti_perference");

                entity.HasKey(e => e.CustomerId);

                entity.Property(e => e.CustomerId).HasColumnName("CUSTOMERID");
                entity.Property(e => e.InstituteName).HasColumnName("INSTITUTENAME");
                entity.Property(e => e.SocietyName).HasColumnName("SOCIETYNAME");
                entity.Property(e => e.ContactPerson).HasColumnName("CONTACTPERSON");
                entity.Property(e => e.Address).HasColumnName("ADDRESS");
                entity.Property(e => e.Place).HasColumnName("PLACE");
                entity.Property(e => e.State).HasColumnName("STATE");
                entity.Property(e => e.CountryId).HasColumnName("COUNTRY_ID");
                entity.Property(e => e.Pincode).HasColumnName("PINCODE");
                entity.Property(e => e.Phone).HasColumnName("PHONE");
                entity.Property(e => e.Fax).HasColumnName("FAX");
                entity.Property(e => e.Email).HasColumnName("EMAIL");
                entity.Property(e => e.Url).HasColumnName("URL");
                entity.Property(e => e.RegNo).HasColumnName("REGNO");
                entity.Property(e => e.RegDate).HasColumnName("REGDATE");
                entity.Property(e => e.PermissionNo).HasColumnName("PERMISSIONNO");
                entity.Property(e => e.PermissionDate).HasColumnName("PERMISSIONDATE");
                entity.Property(e => e.A12No).HasColumnName("A12NO");
                entity.Property(e => e.PanNo).HasColumnName("PANNO");
                entity.Property(e => e.GirNo).HasColumnName("GIRNO");
                entity.Property(e => e.TanNo).HasColumnName("TANNO");
                entity.Property(e => e.AssociationNature).HasColumnName("ASSOCIATIONNATURE");
                entity.Property(e => e.Denomination).HasColumnName("DENOMINATION");
                entity.Property(e => e.OtherAssociationNature).HasColumnName("OTHER_ASSOCIATION_NATURE");
                entity.Property(e => e.OtherDenomination).HasColumnName("OTHER_DENOMINATION");
                entity.Property(e => e.FcriNo).HasColumnName("FCRINO");
                entity.Property(e => e.FcriRegDate).HasColumnName("FCRIREGDATE");
                entity.Property(e => e.EightyGNo).HasColumnName("EIGHTYGNO");
                entity.Property(e => e.EightyGNoRegDate).HasColumnName("EIGHTY_GNO_REG_DATE");
                entity.Property(e => e.LedgerId).HasColumnName("LEDGER_ID");
                entity.Property(e => e.StateId).HasColumnName("STATE_ID");
                entity.Property(e => e.GstNo).HasColumnName("GST_NO");
            });

            modelBuilder.Entity<ProjectCategory>(entity =>
            {
                entity.ToTable("master_project_catogory");

                entity.HasKey(e => e.ProjectCategoryId);

                entity.Property(e => e.ProjectCategoryId).HasColumnName("PROJECT_CATOGORY_ID");
                entity.Property(e => e.ProjectCategoryName).HasColumnName("PROJECT_CATOGORY_NAME");
                entity.Property(e => e.ProjectCategoryGroupId).HasColumnName("PROJECT_CATOGORY_GROUP_ID");
                entity.Property(e => e.ProjectCategoryItrGroupId).HasColumnName("PROJECT_CATOGORY_ITRGROUP_ID");
            });

            modelBuilder.Entity<ProjectCatogoryITRgroup>(entity =>
            {
                entity.ToTable("master_project_catogory_itrgroup");

                entity.HasKey(e => e.ProjectITRgroupID);

                entity.Property(e => e.ProjectITRgroupID).HasColumnName("PROJECT_CATOGORY_ITRGROUP_ID");
                entity.Property(e => e.ProjectITRgroup).HasColumnName("PROJECT_CATOGORY_ITRGROUP");
            });
        }
    }
}
