using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Linq.Expressions;
using ViajeHonesto.Destinations;
using ViajeHonesto.Filtering;
using ViajeHonesto.Reviews;
using ViajeHonesto.Users;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.BlobStoring.Database.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.Users;

namespace ViajeHonesto.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ConnectionStringName("Default")]
public class ViajeHonestoDbContext :
    AbpDbContext<ViajeHonestoDbContext>,
    IIdentityDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */

    #region Entities from the modules

    /* Notice: We only implemented IIdentityProDbContext 
     * and replaced them for this DbContext. This allows you to perform JOIN
     * queries for the entities of these modules over the repositories easily. You
     * typically don't need that for other modules. But, if you need, you can
     * implement the DbContext interface of the needed module and use ReplaceDbContext
     * attribute just like IIdentityProDbContext .
     *
     * More info: Replacing a DbContext of a module ensures that the related module
     * uses this DbContext on runtime. Otherwise, it will use its own DbContext class.
     */

    // Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }
    public DbSet<IdentitySession> Sessions { get; set; }

    #endregion
    public DbSet<Destination> Destinations { get; set; }
    public DbSet<DestinationPhoto> DestinationPhotos { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<UserProfile> UserProfiles { get; set; }


    private readonly ICurrentUser _currentUser;
    protected bool IsUserOwnedFilterEnabled => DataFilter?.IsEnabled<IUserOwned>() ?? false;

    public ViajeHonestoDbContext(DbContextOptions<ViajeHonestoDbContext> options)
        : base(options)
    {

    }

    public ViajeHonestoDbContext(DbContextOptions<ViajeHonestoDbContext> options, ICurrentUser currentUser)
        : base(options)
    {
        _currentUser = currentUser;
    }

    protected override bool ShouldFilterEntity<TEntity>(IMutableEntityType entityType)
    {
        if (typeof(IUserOwned).IsAssignableFrom(typeof(TEntity)))
        {
            return true;
        }

        return base.ShouldFilterEntity<TEntity>(entityType);
    }

    protected override Expression<Func<TEntity, bool>> CreateFilterExpression<TEntity>(ModelBuilder modelBuilder)
    {
        var expression = base.CreateFilterExpression<TEntity>(modelBuilder);

        if (typeof(IUserOwned).IsAssignableFrom(typeof(TEntity)))
        {
            Expression<Func<TEntity, bool>> isActiveFilter = e => !IsUserOwnedFilterEnabled || ((IUserOwned)e).UserId == _currentUser.Id;
            expression = expression == null ? isActiveFilter : QueryFilterExpressionHelper.CombineExpressions(expression, isActiveFilter);
        }

        return expression;
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureFeatureManagement();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureBlobStoring();

        /* Configure your own tables/entities inside here */
        builder.Entity<Destination>(b =>
        {
            b.ToTable(ViajeHonestoConsts.DbTablePrefix + "Destinations", ViajeHonestoConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props
            b.Property(x => x.Name).IsRequired().HasMaxLength(DestinationConsts.MaxNameLength);
            b.Property(x => x.Country).IsRequired().HasMaxLength(DestinationConsts.MaxCountryLength);
            b.Property(x => x.Region).IsRequired().HasMaxLength(DestinationConsts.MaxRegionLength);
            b.Property(x => x.Population).IsRequired();
            b.OwnsOne(x => x.Coordinate, coord =>
            {
                coord.Property(c => c.Latitude).HasColumnName("Latitude").IsRequired();
                coord.Property(c => c.Longitude).HasColumnName("Longitude").IsRequired();
            });

            b.HasMany(x => x.Photos)
                .WithOne(x => x.Destination)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade)
                .HasForeignKey(x => x.DestinationId);

            b.HasIndex(x => x.WikiDataId).IsUnique();
        });

        builder.Entity<DestinationPhoto>(b =>
        {
            b.ToTable(ViajeHonestoConsts.DbTablePrefix + "DestinationPhotos", ViajeHonestoConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Path).IsRequired();
            b.HasKey(dp => new { dp.PhotoId, dp.DestinationId });
        });


        builder.Entity<Review>(b =>
        {
            b.ToTable(ViajeHonestoConsts.DbTablePrefix + "Review", ViajeHonestoConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props
            b.HasKey(x => new { x.DestinationId, x.UserId });

            b.OwnsOne(x => x.Rating, rating =>
            {
                rating.Property(c => c.Value).HasColumnName("Value").IsRequired();
            });

            b.OwnsOne(x => x.Comment, comment =>
            {
                comment.Property(c => c.Comment).HasColumnName("Comment");
            });

            b.HasOne<Destination>().WithMany().HasForeignKey(x => x.DestinationId);
            b.HasOne<IdentityUser>().WithMany().HasForeignKey(x => x.UserId);
        });

        builder.Entity<UserProfile>(b =>
        {
            b.ToTable(ViajeHonestoConsts.DbTablePrefix + "UserProfiles", ViajeHonestoConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props
            b.HasKey(x => x.Id);

            b.HasOne<IdentityUser>()
                .WithOne()
                .HasForeignKey<UserProfile>(x => x.Id)
                .OnDelete(DeleteBehavior.Cascade);

            b.OwnsOne(x => x.NotificationPreference, preference =>
            {
                preference.Property(x => x.OnScreen).HasColumnName("NotificationOnScreen").IsRequired();
                preference.Property(x => x.Email).HasColumnName("NotificationEmail").IsRequired();
                preference.Property(x => x.Frequency).HasColumnName("NotificationFrequency").IsRequired();
            });

            b.OwnsOne(x => x.Photo, photo =>
            {
                photo.Property(x => x.BlobName).HasColumnName("PhotoBlobName").HasMaxLength(UserProfileConsts.MaxProfilePhotoBlobNameLength);
                photo.Property(x => x.ContentType).HasColumnName("PhotoContentType").HasMaxLength(64);
                photo.Property(x => x.SizeInBytes).HasColumnName("PhotoSizeInBytes");
            });
        });

        //builder.Entity<YourEntity>(b =>
        //{
        //    b.ToTable(ViajeHonestoConsts.DbTablePrefix + "YourEntities", ViajeHonestoConsts.DbSchema);
        //    b.ConfigureByConvention(); //auto configure for the base class props
        //    //...
        //});
    }
}
