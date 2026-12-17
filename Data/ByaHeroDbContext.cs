using System;
using System.Collections.Generic;
using ByaHero.Models;
using Microsoft.EntityFrameworkCore;

namespace ByaHero.Data;

public partial class ByaHeroDbContext : DbContext
{
    public ByaHeroDbContext()
    {
    }

    public ByaHeroDbContext(DbContextOptions<ByaHeroDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DatasetMetadatum> DatasetMetadata { get; set; }

    public virtual DbSet<District> Districts { get; set; }

    public virtual DbSet<Place> Places { get; set; }

    public virtual DbSet<ByaHero.Models.Route> Routes { get; set; }

    public virtual DbSet<RouteShape> RouteShapes { get; set; }

    public virtual DbSet<Signage> Signages { get; set; }

    public virtual DbSet<Stop> Stops { get; set; }

    public virtual DbSet<Trip> Trips { get; set; }

    public virtual DbSet<TripStop> TripStops { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)

        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=ByaHero_DummyData;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DatasetMetadatum>(entity =>
        {
            entity.HasKey(e => e.MetadataId).HasName("PK__Dataset___1D1DCD0D0406858C");

            entity.ToTable("Dataset_Metadata");

            entity.Property(e => e.MetadataId)
                .HasMaxLength(10)
                .HasColumnName("Metadata_ID");
            entity.Property(e => e.DatasetVersion)
                .HasMaxLength(50)
                .HasColumnName("Dataset_Version");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.UpdatedAt).HasColumnName("Updated_At");
        });

        modelBuilder.Entity<District>(entity =>
        {
            entity.HasKey(e => e.DistrictId).HasName("PK__District__51E7C00257099838");

            entity.Property(e => e.DistrictId)
                .HasMaxLength(10)
                .HasColumnName("District_ID");
            entity.Property(e => e.DistrictName)
                .HasMaxLength(100)
                .HasColumnName("District_Name");
        });

        modelBuilder.Entity<Place>(entity =>
        {
            entity.HasKey(e => e.PlaceId).HasName("PK__Places__D5C5153C963386B3");

            entity.Property(e => e.PlaceId)
                .HasMaxLength(10)
                .HasColumnName("Place_ID");
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Aliases).HasMaxLength(500);
            entity.Property(e => e.DistrictId)
                .HasMaxLength(10)
                .HasColumnName("District_ID");
            entity.Property(e => e.Latitude).HasColumnType("decimal(10, 7)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(10, 7)");
            entity.Property(e => e.PlaceName)
                .HasMaxLength(150)
                .HasColumnName("Place_Name");
            entity.Property(e => e.PlaceType)
                .HasMaxLength(50)
                .HasColumnName("Place_Type");

            entity.HasOne(d => d.District).WithMany(p => p.Places)
                .HasForeignKey(d => d.DistrictId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Places_Districts");
        });

        modelBuilder.Entity<ByaHero.Models.Route>(entity =>
        {
            entity.HasKey(e => e.RouteId).HasName("PK__Routes__6DC9D9314CF338C1");

            entity.Property(e => e.RouteId)
                .HasMaxLength(10)
                .HasColumnName("Route_ID");
            entity.Property(e => e.AvgSpeedKph)
                .HasColumnType("decimal(6, 2)")
                .HasColumnName("Avg_Speed_Kph");
            entity.Property(e => e.BaseFare)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Base_Fare");
            entity.Property(e => e.DataStatus)
                .HasMaxLength(30)
                .HasColumnName("Data_Status");
            entity.Property(e => e.DestinationDistrict)
                .HasMaxLength(10)
                .HasColumnName("Destination_District");
            entity.Property(e => e.FreeKm)
                .HasColumnType("decimal(6, 2)")
                .HasColumnName("Free_Km");
            entity.Property(e => e.HeadwayMinutes).HasColumnName("Headway_Minutes");
            entity.Property(e => e.OriginDistrict)
                .HasMaxLength(10)
                .HasColumnName("Origin_District");
            entity.Property(e => e.PerKmFare)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Per_Km_Fare");
            entity.Property(e => e.RouteName)
                .HasMaxLength(200)
                .HasColumnName("Route_Name");
            entity.Property(e => e.TransportType)
                .HasMaxLength(50)
                .HasColumnName("Transport_Type");

            entity.HasOne(d => d.DestinationDistrictNavigation).WithMany(p => p.RouteDestinationDistrictNavigations)
                .HasForeignKey(d => d.DestinationDistrict)
                .HasConstraintName("FK_Routes_DestinationDistrict");

            entity.HasOne(d => d.OriginDistrictNavigation).WithMany(p => p.RouteOriginDistrictNavigations)
                .HasForeignKey(d => d.OriginDistrict)
                .HasConstraintName("FK_Routes_OriginDistrict");
        });

        modelBuilder.Entity<RouteShape>(entity =>
        {
            entity.HasKey(e => new { e.ShapeId, e.Sequence });

            entity.ToTable("Route_Shapes");

            entity.Property(e => e.ShapeId)
                .HasMaxLength(10)
                .HasColumnName("Shape_ID");
            entity.Property(e => e.Latitude).HasColumnType("decimal(10, 7)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(10, 7)");
        });

        modelBuilder.Entity<Signage>(entity =>
        {
            entity.HasKey(e => e.SignageId).HasName("PK__Signages__48F877E89C86A7F8");

            entity.Property(e => e.SignageId)
                .HasMaxLength(10)
                .HasColumnName("Signage_ID");
            entity.Property(e => e.DataStatus)
                .HasMaxLength(30)
                .HasColumnName("Data_Status");
            entity.Property(e => e.Direction).HasMaxLength(20);
            entity.Property(e => e.IsPrimary).HasColumnName("Is_Primary");
            entity.Property(e => e.RouteId)
                .HasMaxLength(10)
                .HasColumnName("Route_ID");
            entity.Property(e => e.SignageText)
                .HasMaxLength(500)
                .HasColumnName("Signage_Text");

            entity.HasOne(d => d.Route).WithMany(p => p.Signages)
                .HasForeignKey(d => d.RouteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Signages_Routes");
        });

        modelBuilder.Entity<Stop>(entity =>
        {
            entity.HasKey(e => e.StopId).HasName("PK__Stops__B509D9FA1218839D");

            entity.Property(e => e.StopId)
                .HasMaxLength(10)
                .HasColumnName("Stop_ID");
            entity.Property(e => e.Aliases).HasMaxLength(500);
            entity.Property(e => e.DataStatus)
                .HasMaxLength(30)
                .HasColumnName("Data_Status");
            entity.Property(e => e.DistrictId)
                .HasMaxLength(10)
                .HasColumnName("District_ID");
            entity.Property(e => e.Latitude).HasColumnType("decimal(10, 7)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(10, 7)");
            entity.Property(e => e.PlaceId)
                .HasMaxLength(10)
                .HasColumnName("Place_ID");
            entity.Property(e => e.StopName)
                .HasMaxLength(150)
                .HasColumnName("Stop_Name");
            entity.Property(e => e.StopType)
                .HasMaxLength(50)
                .HasColumnName("Stop_Type");

            entity.HasOne(d => d.District).WithMany(p => p.Stops)
                .HasForeignKey(d => d.DistrictId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Stops_Districts");

            entity.HasOne(d => d.Place).WithMany(p => p.Stops)
                .HasForeignKey(d => d.PlaceId)
                .HasConstraintName("FK_Stops_Places");
        });

        modelBuilder.Entity<Trip>(entity =>
        {
            entity.HasKey(e => e.TripId).HasName("PK__Trips__685272BEEC7C8C78");

            entity.Property(e => e.TripId)
                .HasMaxLength(10)
                .HasColumnName("Trip_ID");
            entity.Property(e => e.Direction).HasMaxLength(20);
            entity.Property(e => e.RouteId)
                .HasMaxLength(10)
                .HasColumnName("Route_ID");
            entity.Property(e => e.ShapeId)
                .HasMaxLength(10)
                .HasColumnName("Shape_ID");
            entity.Property(e => e.TripHeadsign)
                .HasMaxLength(200)
                .HasColumnName("Trip_Headsign");

            entity.HasOne(d => d.Route).WithMany(p => p.Trips)
                .HasForeignKey(d => d.RouteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Trips_Routes");
        });

        modelBuilder.Entity<TripStop>(entity =>
        {
            entity.HasKey(e => new { e.TripId, e.StopSequence });

            entity.ToTable("Trip_Stops");

            entity.Property(e => e.TripId)
                .HasMaxLength(10)
                .HasColumnName("Trip_ID");
            entity.Property(e => e.StopSequence).HasColumnName("Stop_Sequence");
            entity.Property(e => e.StopId)
                .HasMaxLength(10)
                .HasColumnName("Stop_ID");

            entity.HasOne(d => d.Stop).WithMany(p => p.TripStops)
                .HasForeignKey(d => d.StopId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Trip_Stops_Stops");

            entity.HasOne(d => d.Trip).WithMany(p => p.TripStops)
                .HasForeignKey(d => d.TripId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Trip_Stops_Trips");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
