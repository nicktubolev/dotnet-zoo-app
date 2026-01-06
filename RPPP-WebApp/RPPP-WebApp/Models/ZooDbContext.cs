using Microsoft.EntityFrameworkCore;

namespace RPPP_WebApp.Models;

public class ZooDbContext : DbContext
{
    public ZooDbContext(DbContextOptions<ZooDbContext> options) : base(options)
    {
    }

    public DbSet<LocationType> LocationTypes { get; set; }
    public DbSet<ObjectType> ObjectTypes { get; set; }
    public DbSet<AnimalStatus> AnimalStatuses { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<EmploymentType> EmploymentTypes { get; set; }
    public DbSet<EmployeeStatus> EmployeeStatuses { get; set; }
    public DbSet<TaskStatus> TaskStatuses { get; set; }
    public DbSet<AccidentSeverity> AccidentSeverities { get; set; }

    public DbSet<Location> Locations { get; set; }
    public DbSet<Enclosure> Enclosures { get; set; }
    public DbSet<EnclosureObject> EnclosureObjects { get; set; }
    public DbSet<Animal> Animals { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Task> Tasks { get; set; }
    public DbSet<Accident> Accidents { get; set; }
    public DbSet<AccidentWorker> AccidentWorkers { get; set; }
    public DbSet<AccidentAnimal> AccidentAnimals { get; set; }
    public DbSet<GuidedTour> GuidedTours { get; set; }
    public DbSet<CostRecord> CostRecords { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AccidentWorker>()
            .HasKey(aw => new { aw.AccidentId, aw.WorkerId });

        modelBuilder.Entity<AccidentAnimal>()
            .HasKey(aa => new { aa.AccidentId, aa.AnimalId });

        modelBuilder.Entity<Animal>()
            .Property(a => a.MaintenanceCost)
            .HasPrecision(12, 2);

        modelBuilder.Entity<Task>()
            .Property(t => t.Cost)
            .HasPrecision(12, 2);

        modelBuilder.Entity<CostRecord>()
            .Property(c => c.Amount)
            .HasPrecision(12, 2);

        modelBuilder.Entity<Location>()
            .Property(l => l.Name)
            .HasMaxLength(150);

        modelBuilder.Entity<Enclosure>()
            .Property(e => e.Name)
            .HasMaxLength(150);

        modelBuilder.Entity<Animal>()
            .Property(a => a.Nickname)
            .HasMaxLength(150);

        modelBuilder.Entity<Employee>()
            .Property(e => e.FirstName)
            .HasMaxLength(150);

        modelBuilder.Entity<Employee>()
            .Property(e => e.LastName)
            .HasMaxLength(150);

        modelBuilder.Entity<Task>()
            .Property(t => t.Title)
            .HasMaxLength(150);

        modelBuilder.Entity<GuidedTour>()
            .Property(g => g.Name)
            .HasMaxLength(150);

        modelBuilder.Entity<Location>()
            .HasOne(l => l.LocationType)
            .WithMany(lt => lt.Locations)
            .HasForeignKey(l => l.TypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Enclosure>()
            .HasOne(e => e.Location)
            .WithMany(l => l.Enclosures)
            .HasForeignKey(e => e.LocationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EnclosureObject>()
            .HasOne(eo => eo.Enclosure)
            .WithMany(e => e.EnclosureObjects)
            .HasForeignKey(eo => eo.EnclosureId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<EnclosureObject>()
            .HasOne(eo => eo.ObjectType)
            .WithMany(ot => ot.EnclosureObjects)
            .HasForeignKey(eo => eo.ObjectTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Animal>()
            .HasOne(a => a.AnimalStatus)
            .WithMany(as_ => as_.Animals)
            .HasForeignKey(a => a.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Animal>()
            .HasOne(a => a.Enclosure)
            .WithMany(e => e.Animals)
            .HasForeignKey(a => a.EnclosureId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Role)
            .WithMany(r => r.Employees)
            .HasForeignKey(e => e.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Employee>()
            .HasOne(e => e.EmploymentType)
            .WithMany(et => et.Employees)
            .HasForeignKey(e => e.EmploymentTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Employee>()
            .HasOne(e => e.EmployeeStatus)
            .WithMany(es => es.Employees)
            .HasForeignKey(e => e.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Task>()
            .HasOne(t => t.AssignedEmployee)
            .WithMany(e => e.Tasks)
            .HasForeignKey(t => t.AssignedTo)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Task>()
            .HasOne(t => t.TaskStatus)
            .WithMany(ts => ts.Tasks)
            .HasForeignKey(t => t.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Accident>()
            .HasOne(a => a.AccidentSeverity)
            .WithMany(as_ => as_.Accidents)
            .HasForeignKey(a => a.SeverityId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Accident>()
            .HasOne(a => a.Enclosure)
            .WithMany(e => e.Accidents)
            .HasForeignKey(a => a.EnclosureId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Accident>()
            .HasOne(a => a.ReportedByEmployee)
            .WithMany(e => e.Accidents)
            .HasForeignKey(a => a.ReportedBy)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AccidentWorker>()
            .HasOne(aw => aw.Accident)
            .WithMany(a => a.AccidentWorkers)
            .HasForeignKey(aw => aw.AccidentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AccidentWorker>()
            .HasOne(aw => aw.Worker)
            .WithMany(e => e.AccidentWorkers)
            .HasForeignKey(aw => aw.WorkerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AccidentAnimal>()
            .HasOne(aa => aa.Accident)
            .WithMany(a => a.AccidentAnimals)
            .HasForeignKey(aa => aa.AccidentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AccidentAnimal>()
            .HasOne(aa => aa.Animal)
            .WithMany(a => a.AccidentAnimals)
            .HasForeignKey(aa => aa.AnimalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GuidedTour>()
            .HasOne(gt => gt.GuideEmployee)
            .WithMany(e => e.GuidedTours)
            .HasForeignKey(gt => gt.GuideId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CostRecord>()
            .HasOne(cr => cr.RelatedAnimal)
            .WithMany(a => a.CostRecords)
            .HasForeignKey(cr => cr.RelatedAnimalId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<CostRecord>()
            .HasOne(cr => cr.RelatedEnclosure)
            .WithMany(e => e.CostRecords)
            .HasForeignKey(cr => cr.RelatedEnclosureId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<CostRecord>()
            .HasOne(cr => cr.RelatedTask)
            .WithMany(t => t.CostRecords)
            .HasForeignKey(cr => cr.RelatedTaskId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

