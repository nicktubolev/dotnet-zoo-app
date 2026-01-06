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

        modelBuilder.Entity<LocationType>(entity =>
        {
            entity.ToTable("location_types");
            entity.Property(e => e.TypeId).HasColumnName("type_id");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Description).HasColumnName("description");
        });

        modelBuilder.Entity<Location>(entity =>
        {
            entity.ToTable("locations");
            entity.Property(e => e.LocationId).HasColumnName("location_id");
            entity.Property(e => e.TypeId).HasColumnName("type_id");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.HasOne(l => l.LocationType)
                .WithMany(lt => lt.Locations)
                .HasForeignKey(l => l.TypeId)
                .HasPrincipalKey(lt => lt.TypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ObjectType>(entity =>
        {
            entity.ToTable("object_types");
            entity.Property(e => e.TypeId).HasColumnName("type_id");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Description).HasColumnName("description");
        });

        modelBuilder.Entity<Enclosure>(entity =>
        {
            entity.ToTable("enclosures");
            entity.Property(e => e.EnclosureId).HasColumnName("enclosure_id");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.LocationId).HasColumnName("location_id");
            entity.Property(e => e.Type).HasColumnName("type");
            entity.Property(e => e.AreaSqM).HasColumnName("area_sq_m");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.HasOne(e => e.Location)
                .WithMany(l => l.Enclosures)
                .HasForeignKey(e => e.LocationId)
                .HasPrincipalKey(l => l.LocationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EnclosureObject>(entity =>
        {
            entity.ToTable("enclosure_objects");
            entity.Property(e => e.ObjectId).HasColumnName("object_id");
            entity.Property(e => e.EnclosureId).HasColumnName("enclosure_id");
            entity.Property(e => e.ObjectTypeId).HasColumnName("object_type_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.HasOne(eo => eo.Enclosure)
                .WithMany(e => e.EnclosureObjects)
                .HasForeignKey(eo => eo.EnclosureId)
                .HasPrincipalKey(e => e.EnclosureId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(eo => eo.ObjectType)
                .WithMany(ot => ot.EnclosureObjects)
                .HasForeignKey(eo => eo.ObjectTypeId)
                .HasPrincipalKey(ot => ot.TypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AnimalStatus>(entity =>
        {
            entity.ToTable("animal_statuses");
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.Name).HasColumnName("name");
        });

        modelBuilder.Entity<Animal>(entity =>
        {
            entity.ToTable("animals");
            entity.Property(e => e.AnimalId).HasColumnName("animal_id");
            entity.Property(e => e.Nickname).HasColumnName("nickname");
            entity.Property(e => e.SerialNumber).HasColumnName("serial_number");
            entity.Property(e => e.IsGroup).HasColumnName("is_group");
            entity.Property(e => e.GroupCount).HasColumnName("group_count");
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.AcquisitionDate).HasColumnName("acquisition_date");
            entity.Property(e => e.AcquisitionMethod).HasColumnName("acquisition_method");
            entity.Property(e => e.Origin).HasColumnName("origin");
            entity.Property(e => e.MaintenanceCost).HasColumnName("maintenance_cost").HasPrecision(12, 2);
            entity.Property(e => e.EnclosureId).HasColumnName("enclosure_id");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.HasOne(a => a.AnimalStatus)
                .WithMany(as_ => as_.Animals)
                .HasForeignKey(a => a.StatusId)
                .HasPrincipalKey(as_ => as_.StatusId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.Enclosure)
                .WithMany(e => e.Animals)
                .HasForeignKey(a => a.EnclosureId)
                .HasPrincipalKey(e => e.EnclosureId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("roles");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.Name).HasColumnName("name");
        });

        modelBuilder.Entity<EmploymentType>(entity =>
        {
            entity.ToTable("employment_types");
            entity.Property(e => e.TypeId).HasColumnName("type_id");
            entity.Property(e => e.Name).HasColumnName("name");
        });

        modelBuilder.Entity<EmployeeStatus>(entity =>
        {
            entity.ToTable("employee_statuses");
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.Name).HasColumnName("name");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("employees");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.FirstName).HasColumnName("first_name");
            entity.Property(e => e.LastName).HasColumnName("last_name");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.EmploymentTypeId).HasColumnName("employment_type_id");
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.Phone).HasColumnName("phone");
            entity.Property(e => e.HireDate).HasColumnName("hire_date");
            entity.Property(e => e.Skills).HasColumnName("skills");
            entity.Property(e => e.Licenses).HasColumnName("licenses");
            entity.Property(e => e.LicenseExpiration).HasColumnName("license_expiration");
            entity.Property(e => e.WorkingHours).HasColumnName("working_hours");
            entity.Property(e => e.Availability).HasColumnName("availability");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.Note).HasColumnName("note");
            entity.HasOne(e => e.Role)
                .WithMany(r => r.Employees)
                .HasForeignKey(e => e.RoleId)
                .HasPrincipalKey(r => r.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.EmploymentType)
                .WithMany(et => et.Employees)
                .HasForeignKey(e => e.EmploymentTypeId)
                .HasPrincipalKey(et => et.TypeId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.EmployeeStatus)
                .WithMany(es => es.Employees)
                .HasForeignKey(e => e.StatusId)
                .HasPrincipalKey(es => es.StatusId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TaskStatus>(entity =>
        {
            entity.ToTable("task_statuses");
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.Name).HasColumnName("name");
        });

        modelBuilder.Entity<Task>(entity =>
        {
            entity.ToTable("tasks");
            entity.Property(e => e.TaskId).HasColumnName("task_id");
            entity.Property(e => e.Title).HasColumnName("title");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Type).HasColumnName("type");
            entity.Property(e => e.AssignedTo).HasColumnName("assigned_to");
            entity.Property(e => e.ScheduledAt).HasColumnName("scheduled_at");
            entity.Property(e => e.CompletedAt).HasColumnName("completed_at");
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.Cost).HasColumnName("cost").HasPrecision(12, 2);
            entity.HasOne(t => t.AssignedEmployee)
                .WithMany(e => e.Tasks)
                .HasForeignKey(t => t.AssignedTo)
                .HasPrincipalKey(e => e.UserId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(t => t.TaskStatus)
                .WithMany(ts => ts.Tasks)
                .HasForeignKey(t => t.StatusId)
                .HasPrincipalKey(ts => ts.StatusId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AccidentSeverity>(entity =>
        {
            entity.ToTable("accident_severities");
            entity.Property(e => e.SeverityId).HasColumnName("severity_id");
            entity.Property(e => e.Name).HasColumnName("name");
        });

        modelBuilder.Entity<Accident>(entity =>
        {
            entity.ToTable("accidents");
            entity.Property(e => e.AccidentId).HasColumnName("accident_id");
            entity.Property(e => e.DateOccurred).HasColumnName("date_occurred");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.SeverityId).HasColumnName("severity_id");
            entity.Property(e => e.EnclosureId).HasColumnName("enclosure_id");
            entity.Property(e => e.ReportedBy).HasColumnName("reported_by");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.HasOne(a => a.AccidentSeverity)
                .WithMany(as_ => as_.Accidents)
                .HasForeignKey(a => a.SeverityId)
                .HasPrincipalKey(as_ => as_.SeverityId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.Enclosure)
                .WithMany(e => e.Accidents)
                .HasForeignKey(a => a.EnclosureId)
                .HasPrincipalKey(e => e.EnclosureId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.ReportedByEmployee)
                .WithMany(e => e.Accidents)
                .HasForeignKey(a => a.ReportedBy)
                .HasPrincipalKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AccidentWorker>(entity =>
        {
            entity.ToTable("accident_workers");
            entity.Property(e => e.AccidentId).HasColumnName("accident_id");
            entity.Property(e => e.WorkerId).HasColumnName("worker_id");
            entity.Property(e => e.WorkerRole).HasColumnName("worker_role");
            entity.HasKey(aw => new { aw.AccidentId, aw.WorkerId });
            entity.HasOne(aw => aw.Accident)
                .WithMany(a => a.AccidentWorkers)
                .HasForeignKey(aw => aw.AccidentId)
                .HasPrincipalKey(a => a.AccidentId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(aw => aw.Worker)
                .WithMany(e => e.AccidentWorkers)
                .HasForeignKey(aw => aw.WorkerId)
                .HasPrincipalKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AccidentAnimal>(entity =>
        {
            entity.ToTable("accident_animals");
            entity.Property(e => e.AccidentId).HasColumnName("accident_id");
            entity.Property(e => e.AnimalId).HasColumnName("animal_id");
            entity.Property(e => e.RoleInAccident).HasColumnName("role_in_accident");
            entity.Property(e => e.InjuryDescription).HasColumnName("injury_description");
            entity.HasKey(aa => new { aa.AccidentId, aa.AnimalId });
            entity.HasOne(aa => aa.Accident)
                .WithMany(a => a.AccidentAnimals)
                .HasForeignKey(aa => aa.AccidentId)
                .HasPrincipalKey(a => a.AccidentId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(aa => aa.Animal)
                .WithMany(a => a.AccidentAnimals)
                .HasForeignKey(aa => aa.AnimalId)
                .HasPrincipalKey(a => a.AnimalId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<GuidedTour>(entity =>
        {
            entity.ToTable("guided_tours");
            entity.Property(e => e.TourId).HasColumnName("tour_id");
            entity.Property(e => e.GuideId).HasColumnName("guide_id");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.DateScheduled).HasColumnName("date_scheduled");
            entity.Property(e => e.DurationMinutes).HasColumnName("duration_minutes");
            entity.Property(e => e.VisitorsCount).HasColumnName("visitors_count");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.HasOne(gt => gt.GuideEmployee)
                .WithMany(e => e.GuidedTours)
                .HasForeignKey(gt => gt.GuideId)
                .HasPrincipalKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CostRecord>(entity =>
        {
            entity.ToTable("cost_records");
            entity.Property(e => e.CostId).HasColumnName("cost_id");
            entity.Property(e => e.RelatedType).HasColumnName("related_type");
            entity.Property(e => e.RelatedAnimalId).HasColumnName("related_animal_id");
            entity.Property(e => e.RelatedEnclosureId).HasColumnName("related_enclosure_id");
            entity.Property(e => e.RelatedTaskId).HasColumnName("related_task_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Amount).HasColumnName("amount").HasPrecision(12, 2);
            entity.Property(e => e.RecordedAt).HasColumnName("recorded_at");
            entity.HasOne(cr => cr.RelatedAnimal)
                .WithMany(a => a.CostRecords)
                .HasForeignKey(cr => cr.RelatedAnimalId)
                .HasPrincipalKey(a => a.AnimalId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(cr => cr.RelatedEnclosure)
                .WithMany(e => e.CostRecords)
                .HasForeignKey(cr => cr.RelatedEnclosureId)
                .HasPrincipalKey(e => e.EnclosureId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(cr => cr.RelatedTask)
                .WithMany(t => t.CostRecords)
                .HasForeignKey(cr => cr.RelatedTaskId)
                .HasPrincipalKey(t => t.TaskId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
