using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace TradingCardsWiki.Database.Entities
{
    public partial class TradingCardsWikiContext : DbContext
    {
        public TradingCardsWikiContext()
        {
        }

        public TradingCardsWikiContext(DbContextOptions<TradingCardsWikiContext> options)
            : base(options)
        {
        }

        public virtual DbSet<AspNetRoleClaims> AspNetRoleClaims { get; set; }
        public virtual DbSet<AspNetRoles> AspNetRoles { get; set; }
        public virtual DbSet<AspNetUser> AspNetUsers { get; set; }
        public virtual DbSet<AspNetUserClaims> AspNetUserClaims { get; set; }
        public virtual DbSet<AspNetUserLogins> AspNetUserLogins { get; set; }
        public virtual DbSet<AspNetUserRoles> AspNetUserRoles { get; set; }
        public virtual DbSet<AspNetUserTokens> AspNetUserTokens { get; set; }
        public virtual DbSet<Bitmap> Bitmaps { get; set; }
        public virtual DbSet<BitmapFormat> BitmapFormats { get; set; }
        public virtual DbSet<BitmapFormatName> BitmapFormatNames { get; set; }
        public virtual DbSet<Card> Cards { get; set; }
        public virtual DbSet<CardChecklist> CardChecklists { get; set; }
        public virtual DbSet<CardFace> CardFaces { get; set; }
        public virtual DbSet<CardFaceImage> CardFaceImages { get; set; }
        public virtual DbSet<CardSet> CardSets { get; set; }
        public virtual DbSet<CardSetChecklist> CardSetChecklists { get; set; }
        public virtual DbSet<CardSetImage> CardSetImages { get; set; }
        public virtual DbSet<CardSetRevision> CardSetRevisions { get; set; }
        public virtual DbSet<CardSize> CardSizes { get; set; }
        public virtual DbSet<Checklist> Checklists { get; set; }
        public virtual DbSet<Day> Days { get; set; }
        public virtual DbSet<DeviceCodes> DeviceCodes { get; set; }
        public virtual DbSet<FileContent> FileContents { get; set; }
        public virtual DbSet<Genre> Genres { get; set; }
        public virtual DbSet<Image> Images { get; set; }
        public virtual DbSet<LogEntry> LogEntries { get; set; }
        public virtual DbSet<Manufacturer> Manufacturers { get; set; }
        public virtual DbSet<Month> Months { get; set; }
        public virtual DbSet<Parallel> Parallels { get; set; }
        public virtual DbSet<PersistedGrants> PersistedGrants { get; set; }
        public virtual DbSet<ProfilerEntry> ProfilerEntries { get; set; }
        public virtual DbSet<Release> Releases { get; set; }
        public virtual DbSet<ReleaseGenre> ReleaseGenres { get; set; }
        public virtual DbSet<Setting> Settings { get; set; }
        public virtual DbSet<Year> Years { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
              throw new Exception("Manual configuration of TradingCardsWikiContext detected!  This is usually the result of performing a 'new TradingCardsWikiContext()' when the context should be created via the services.");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AspNetRoleClaims>(entity =>
            {
                entity.HasIndex(e => e.RoleId);

                entity.Property(e => e.RoleId).IsRequired();

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.AspNetRoleClaims)
                    .HasForeignKey(d => d.RoleId);
            });

            modelBuilder.Entity<AspNetRoles>(entity =>
            {
                entity.HasIndex(e => e.NormalizedName)
                    .HasName("RoleNameIndex")
                    .IsUnique()
                    .HasFilter("([NormalizedName] IS NOT NULL)");

                entity.Property(e => e.Name).HasMaxLength(256);

                entity.Property(e => e.NormalizedName).HasMaxLength(256);
            });

            modelBuilder.Entity<AspNetUser>(entity =>
            {
                entity.HasIndex(e => e.NormalizedEmail)
                    .HasName("EmailIndex");

                entity.HasIndex(e => e.NormalizedUserName)
                    .HasName("UserNameIndex")
                    .IsUnique()
                    .HasFilter("([NormalizedUserName] IS NOT NULL)");

                entity.Property(e => e.Id)
                    .HasMaxLength(36)
                    .IsUnicode(false);

                entity.Property(e => e.Email).HasMaxLength(256);

                entity.Property(e => e.NormalizedEmail).HasMaxLength(256);

                entity.Property(e => e.NormalizedUserName).HasMaxLength(256);

                entity.Property(e => e.UserName).HasMaxLength(256);
            });

            modelBuilder.Entity<AspNetUserClaims>(entity =>
            {
                entity.HasIndex(e => e.UserId);

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .HasMaxLength(36)
                    .IsUnicode(false);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.AspNetUserClaims)
                    .HasForeignKey(d => d.UserId);
            });

            modelBuilder.Entity<AspNetUserLogins>(entity =>
            {
                entity.HasKey(e => new { e.LoginProvider, e.ProviderKey });

                entity.HasIndex(e => e.UserId);

                entity.Property(e => e.LoginProvider).HasMaxLength(128);

                entity.Property(e => e.ProviderKey).HasMaxLength(128);

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .HasMaxLength(36)
                    .IsUnicode(false);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.AspNetUserLogins)
                    .HasForeignKey(d => d.UserId);
            });

            modelBuilder.Entity<AspNetUserRoles>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.RoleId });

                entity.HasIndex(e => e.RoleId);

                entity.Property(e => e.UserId)
                    .HasMaxLength(36)
                    .IsUnicode(false);

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.AspNetUserRoles)
                    .HasForeignKey(d => d.RoleId);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.AspNetUserRoles)
                    .HasForeignKey(d => d.UserId);
            });

            modelBuilder.Entity<AspNetUserTokens>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });

                entity.Property(e => e.UserId)
                    .HasMaxLength(36)
                    .IsUnicode(false);

                entity.Property(e => e.LoginProvider).HasMaxLength(128);

                entity.Property(e => e.Name).HasMaxLength(128);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.AspNetUserTokens)
                    .HasForeignKey(d => d.UserId);
            });

            modelBuilder.Entity<Bitmap>(entity =>
            {
                entity.Property(e => e.ContentType)
                    .IsRequired()
                    .HasMaxLength(36)
                    .IsUnicode(false);

                entity.HasOne(d => d.BitmapFormat)
                    .WithMany(p => p.Bitmaps)
                    .HasForeignKey(d => d.BitmapFormatId)
                    .HasConstraintName("FK_Bitmaps_BitmapFormats");

                entity.HasOne(d => d.FileContent)
                    .WithMany(p => p.Bitmaps)
                    .HasForeignKey(d => d.FileContentId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Bitmaps_FileContents");

                entity.HasOne(d => d.Image)
                    .WithMany(p => p.Bitmaps)
                    .HasForeignKey(d => d.ImageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Bitmaps_Images");
            });

            modelBuilder.Entity<BitmapFormat>(entity =>
            {
                entity.Property(e => e.Description)
                    .IsRequired()
                    .IsUnicode(false);
            });

            modelBuilder.Entity<BitmapFormatName>(entity =>
            {
                entity.HasKey(e => e.Name);

                entity.Property(e => e.Name)
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.HasOne(d => d.BitmapFormat)
                    .WithMany(p => p.BitmapFormatNames)
                    .HasForeignKey(d => d.BitmapFormatId)
                    .HasConstraintName("FK_BitmapFormatNames_BitmapFormats");
            });

            modelBuilder.Entity<Card>(entity =>
            {
                entity.HasIndex(e => e.CardSetRevisionId)
                    .HasName("NonClusteredIndex-20211123-085059");

                entity.Property(e => e.Id).HasComment("The primary/unique key for each card.");

                entity.Property(e => e.EBayKeywords)
                    .HasColumnName("eBayKeywords")
                    .HasMaxLength(1024)
                    .IsUnicode(false);

                entity.Property(e => e.Guid)
                    .IsRequired()
                    .HasMaxLength(36)
                    .IsUnicode(false);

                entity.Property(e => e.Notes)
                    .IsRequired()
                    .HasMaxLength(1024)
                    .IsUnicode(false);

                entity.Property(e => e.Number)
                    .IsRequired()
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasComment("The number printed on the card.  NULL, if the card number is unknown.  Blank if there is no number printed on the card.");

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(1024)
                    .IsUnicode(false);

                entity.HasOne(d => d.BackFace)
                    .WithMany(p => p.CardBackFace)
                    .HasForeignKey(d => d.BackFaceId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Cards_CardFaces_Back");

                entity.HasOne(d => d.CardSetRevision)
                    .WithMany(p => p.Cards)
                    .HasForeignKey(d => d.CardSetRevisionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Cards_CardSetRevisions");

                entity.HasOne(d => d.FrontFace)
                    .WithMany(p => p.CardFrontFace)
                    .HasForeignKey(d => d.FrontFaceId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Cards_CardFaces_Front");
            });

            modelBuilder.Entity<CardChecklist>(entity =>
            {
                entity.HasKey(e => new { e.ChecklistId, e.CardId });

                entity.HasOne(d => d.Card)
                    .WithMany(p => p.CardChecklists)
                    .HasForeignKey(d => d.CardId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CardChecklists_Cards");

                entity.HasOne(d => d.Checklist)
                    .WithMany(p => p.CardChecklists)
                    .HasForeignKey(d => d.ChecklistId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CardChecklists_Checklists");
            });

            modelBuilder.Entity<CardFace>(entity =>
            {
                entity.Property(e => e.Caption)
                    .IsRequired()
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.HasOne(d => d.DefaultCardFaceImage)
                    .WithMany(p => p.CardFaces)
                    .HasForeignKey(d => d.DefaultCardFaceImageId)
                    .HasConstraintName("FK_CardFaces_CardFaceImages");
            });

            modelBuilder.Entity<CardFaceImage>(entity =>
            {
                entity.Property(e => e.CardSetGuid)
                    .IsRequired()
                    .HasMaxLength(36)
                    .IsUnicode(false);

                entity.Property(e => e.Filename)
                    .IsRequired()
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.HasOne(d => d.CardFace)
                    .WithMany(p => p.CardFaceImages)
                    .HasForeignKey(d => d.CardFaceId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CardFaceImages_CardFaces");

                entity.HasOne(d => d.CardSet)
                    .WithMany(p => p.CardFaceImages)
                    .HasForeignKey(d => d.CardSetGuid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CardFaceImages_CardSets");

                entity.HasOne(d => d.Image)
                    .WithMany(p => p.CardFaceImages)
                    .HasForeignKey(d => d.ImageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CardFaceImages_Images");
            });

            modelBuilder.Entity<CardSet>(entity =>
            {
                entity.HasKey(e => e.Guid)
                    .HasName("PK_CardSetGuids");

                entity.Property(e => e.Guid)
                    .HasMaxLength(36)
                    .IsUnicode(false);

                entity.Property(e => e.Created).HasColumnType("datetime");

                entity.HasOne(d => d.Release)
                    .WithMany(p => p.CardSets)
                    .HasForeignKey(d => d.ReleaseId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CardSetGuids_Releases");
            });

            modelBuilder.Entity<CardSetChecklist>(entity =>
            {
                entity.HasKey(e => new { e.ChecklistId, e.CardSetRevisionId });

                entity.HasOne(d => d.CardSetRevision)
                    .WithMany(p => p.CardSetChecklists)
                    .HasForeignKey(d => d.CardSetRevisionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CardSetChecklists_CardSetRevisions");

                entity.HasOne(d => d.Checklist)
                    .WithMany(p => p.CardSetChecklists)
                    .HasForeignKey(d => d.ChecklistId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CardSetChecklists_Checklists");
            });

            modelBuilder.Entity<CardSetImage>(entity =>
            {
                entity.HasKey(e => new { e.ImageId, e.CardSetGuid })
                    .HasName("PK_CardSetImages_1");

                entity.Property(e => e.CardSetGuid)
                    .HasMaxLength(36)
                    .IsUnicode(false);

                entity.Property(e => e.Filename)
                    .IsRequired()
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.HasOne(d => d.CardSet)
                    .WithMany(p => p.CardSetImages)
                    .HasForeignKey(d => d.CardSetGuid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CardSetImages_CardSetGuids");

                entity.HasOne(d => d.Image)
                    .WithMany(p => p.CardSetImages)
                    .HasForeignKey(d => d.ImageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CardSetImages_Images");
            });

            modelBuilder.Entity<CardSetRevision>(entity =>
            {
                entity.Property(e => e.AutoNumberFormat)
                    .IsRequired()
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.CardSetGuid)
                    .IsRequired()
                    .HasMaxLength(36)
                    .IsUnicode(false);

                entity.Property(e => e.Created).HasColumnType("datetime");

                entity.Property(e => e.EdgeColor)
                    .IsRequired()
                    .HasMaxLength(7)
                    .IsUnicode(false);

                entity.Property(e => e.Expired).HasColumnType("datetime");

                entity.Property(e => e.NumberOfCards).HasComment("The number of unique (non-parallel) cards in the set.");

                entity.Property(e => e.Numbering)
                    .IsRequired()
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.HasOne(d => d.CardSet)
                    .WithMany(p => p.CardSetRevisions)
                    .HasForeignKey(d => d.CardSetGuid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CardSets_CardSetGuids");

                entity.HasOne(d => d.CardSize)
                    .WithMany(p => p.CardSetRevisions)
                    .HasForeignKey(d => d.CardSizeId)
                    .HasConstraintName("FK_CardSets_CardSizes");

                entity.HasOne(d => d.DefaultCard)
                    .WithMany(p => p.CardSetRevisions)
                    .HasForeignKey(d => d.DefaultCardId)
                    .HasConstraintName("FK_CardSets_Cards");
            });

            modelBuilder.Entity<CardSize>(entity =>
            {
                entity.Property(e => e.OwnerUserId)
                    .IsRequired()
                    .HasMaxLength(36)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.HasOne(d => d.OwnerUser)
                    .WithMany(p => p.CardSizes)
                    .HasForeignKey(d => d.OwnerUserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CardSizes_AspNetUsers");
            });

            modelBuilder.Entity<Checklist>(entity =>
            {
                entity.Property(e => e.AskValue).HasColumnType("smallmoney");

                entity.Property(e => e.Cost).HasColumnType("smallmoney");

                entity.Property(e => e.Grade)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.LotName)
                    .IsRequired()
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.Notes).IsUnicode(false);

                entity.Property(e => e.PurchaseDate).HasColumnType("date");

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .HasMaxLength(36)
                    .IsUnicode(false);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Checklists)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Checklists_AspNetUsers");
            });

            modelBuilder.Entity<Day>(entity =>
            {
                entity.HasKey(e => e.Number);

                entity.Property(e => e.Number).ValueGeneratedNever();
            });

            modelBuilder.Entity<DeviceCodes>(entity =>
            {
                entity.HasKey(e => e.UserCode);

                entity.HasIndex(e => e.DeviceCode)
                    .IsUnique();

                entity.HasIndex(e => e.Expiration);

                entity.Property(e => e.UserCode).HasMaxLength(200);

                entity.Property(e => e.ClientId)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Data).IsRequired();

                entity.Property(e => e.DeviceCode)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.SubjectId).HasMaxLength(200);
            });

            modelBuilder.Entity<FileContent>(entity =>
            {
                entity.Property(e => e.ContentType)
                    .IsRequired()
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.Data).IsRequired();
            });

            modelBuilder.Entity<Genre>(entity =>
            {
                entity.Property(e => e.Id).HasComment("The primary/unique key for each genre.");

                entity.Property(e => e.OwnerUserId)
                    .IsRequired()
                    .HasMaxLength(36)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasComment("The title/name of the genre.  Cannot be NULL.");

                entity.HasOne(d => d.OwnerUser)
                    .WithMany(p => p.Genres)
                    .HasForeignKey(d => d.OwnerUserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Genres_AspNetUsers");
            });

            modelBuilder.Entity<Image>(entity =>
            {
                entity.Property(e => e.OriginalFilename)
                    .IsRequired()
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Text).IsUnicode(false);
            });

            modelBuilder.Entity<LogEntry>(entity =>
            {
                entity.Property(e => e.DateTime).HasColumnType("datetime");

                entity.Property(e => e.Message)
                    .IsRequired()
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Manufacturer>(entity =>
            {
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.OwnerUserId)
                    .IsRequired()
                    .HasMaxLength(36)
                    .IsUnicode(false);

                entity.HasOne(d => d.OwnerUser)
                    .WithMany(p => p.Manufacturers)
                    .HasForeignKey(d => d.OwnerUserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Manufacturers_AspNetUsers");
            });

            modelBuilder.Entity<Month>(entity =>
            {
                entity.HasKey(e => e.Number);

                entity.Property(e => e.Number).ValueGeneratedNever();

                entity.Property(e => e.Abbreviation)
                    .IsRequired()
                    .HasMaxLength(3)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(9)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Parallel>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.HasOne(d => d.CardSetRevision)
                    .WithMany(p => p.Parallels)
                    .HasForeignKey(d => d.CardSetRevisionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Parallels_CardSetRevisions");
            });

            modelBuilder.Entity<PersistedGrants>(entity =>
            {
                entity.HasKey(e => e.Key);

                entity.HasIndex(e => e.Expiration);

                entity.HasIndex(e => new { e.SubjectId, e.ClientId, e.Type });

                entity.Property(e => e.Key).HasMaxLength(200);

                entity.Property(e => e.ClientId)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Data).IsRequired();

                entity.Property(e => e.SubjectId).HasMaxLength(200);

                entity.Property(e => e.Type)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<ProfilerEntry>(entity =>
            {
                entity.Property(e => e.AdditionalData).IsUnicode(false);

                entity.Property(e => e.DateTime).HasColumnType("datetime");

                entity.Property(e => e.ProfileName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Release>(entity =>
            {
                entity.Property(e => e.Comments)
                    .IsRequired()
                    .HasMaxLength(1024)
                    .IsUnicode(false)
                    .HasComment("Any additional comments.  Cannot be NULL.");

                entity.Property(e => e.ManufacturerId).HasComment("Foreign key to the manufacturer.  NULL, if the manufacturer is unknown or bootleg.");

                entity.Property(e => e.OwnerUserId)
                    .IsRequired()
                    .HasMaxLength(36)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasComment("The title of the release.  Cannot be NULL.  Do not include the year or manufacturer.");

                entity.HasOne(d => d.DayNavigation)
                    .WithMany(p => p.Releases)
                    .HasForeignKey(d => d.Day)
                    .HasConstraintName("FK_Releases_Days");

                entity.HasOne(d => d.Manufacturer)
                    .WithMany(p => p.Releases)
                    .HasForeignKey(d => d.ManufacturerId)
                    .HasConstraintName("FK_Releases_Manufacturers");

                entity.HasOne(d => d.MonthNavigation)
                    .WithMany(p => p.Releases)
                    .HasForeignKey(d => d.Month)
                    .HasConstraintName("FK_Releases_Months");

                entity.HasOne(d => d.OwnerUser)
                    .WithMany(p => p.Releases)
                    .HasForeignKey(d => d.OwnerUserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Releases_AspNetUsers");

                entity.HasOne(d => d.YearNavigation)
                    .WithMany(p => p.Releases)
                    .HasForeignKey(d => d.Year)
                    .HasConstraintName("FK_Releases_Years");
            });

            modelBuilder.Entity<ReleaseGenre>(entity =>
            {
                entity.HasKey(e => new { e.GenreId, e.ReleaseId });

                entity.Property(e => e.GenreId).HasColumnName("GenreID");

                entity.Property(e => e.ReleaseId).HasColumnName("ReleaseID");

                entity.HasOne(d => d.Genre)
                    .WithMany(p => p.ReleaseGenres)
                    .HasForeignKey(d => d.GenreId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ReleaseGenres_Genres");

                entity.HasOne(d => d.Release)
                    .WithMany(p => p.ReleaseGenres)
                    .HasForeignKey(d => d.ReleaseId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ReleaseGenres_Releases");
            });

            modelBuilder.Entity<Setting>(entity =>
            {
                entity.HasKey(e => e.Name);

                entity.Property(e => e.Name)
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.DateTimeValue).HasColumnType("datetime");

                entity.Property(e => e.LongDescription)
                    .IsRequired()
                    .IsUnicode(false);

                entity.Property(e => e.ShortDescription)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.StringValue).IsUnicode(false);
            });

            modelBuilder.Entity<Year>(entity =>
            {
                entity.HasKey(e => e.Number);

                entity.Property(e => e.Number).ValueGeneratedNever();
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
