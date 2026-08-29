using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ORM_1.DBFirstModel;

public partial class AirplaneDbContext : DbContext
{
    public AirplaneDbContext()
    {
    }

    public AirplaneDbContext(DbContextOptions<AirplaneDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Airplane> Airplanes { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<FlightType> FlightTypes { get; set; }

    public virtual DbSet<Pilot> Pilots { get; set; }

    public virtual DbSet<Schedule> Schedules { get; set; }

    public virtual DbSet<Ticket> Tickets { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-2G5STS8;Initial Catalog=Airplane_DB;Integrated Security=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Airplane>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Airplane__3214EC0779B14AF5");

            entity.Property(e => e.Model).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Cities__3214EC07D102A65F");

            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<FlightType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__FlightTy__3214EC0760A88E77");

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Pilot>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Pilots__3214EC0715C543F4");

            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Surname).HasMaxLength(100);
        });

        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Schedule__3214EC07250D92FB");

            entity.Property(e => e.ArrivalTime).HasColumnType("datetime");
            entity.Property(e => e.DepartureTime).HasColumnType("datetime");

            entity.HasOne(d => d.Airplane).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.AirplaneId)
                .HasConstraintName("FK__Schedules__Airpl__5441852A");

            entity.HasOne(d => d.FromCity).WithMany(p => p.ScheduleFromCities)
                .HasForeignKey(d => d.FromCityId)
                .HasConstraintName("FK__Schedules__FromC__52593CB8");

            entity.HasOne(d => d.Pilot).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.PilotId)
                .HasConstraintName("FK__Schedules__Pilot__5535A963");

            entity.HasOne(d => d.ToCity).WithMany(p => p.ScheduleToCities)
                .HasForeignKey(d => d.ToCityId)
                .HasConstraintName("FK__Schedules__ToCit__534D60F1");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tickets__3214EC071292CEF9");

            entity.Property(e => e.PassengerName).HasMaxLength(100);

            entity.HasOne(d => d.FlightType).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.FlightTypeId)
                .HasConstraintName("FK__Tickets__FlightT__59063A47");

            entity.HasOne(d => d.Schedule).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.ScheduleId)
                .HasConstraintName("FK__Tickets__Schedul__5812160E");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
