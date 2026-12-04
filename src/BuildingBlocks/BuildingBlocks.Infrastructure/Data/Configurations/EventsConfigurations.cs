using LMS.BuildingBlocks.Domain.Entities.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.BuildingBlocks.Infrastructure.Data.Configurations;

public class LibraryEventConfiguration : IEntityTypeConfiguration<LibraryEvent>
{
    public void Configure(EntityTypeBuilder<LibraryEvent> builder)
    {
        builder.ToTable("LibraryEvents", "events");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).IsRequired().HasMaxLength(250);
        builder.Property(e => e.Category).IsRequired().HasMaxLength(100);
        builder.Property(e => e.EventType).IsRequired().HasMaxLength(50);
        builder.Property(e => e.Venue).HasMaxLength(200);
        builder.Property(e => e.BannerImageUrl).HasMaxLength(500);
        builder.Property(e => e.OrganizerName).HasMaxLength(150);
        builder.Property(e => e.Status).IsRequired().HasMaxLength(50);
        builder.Property(e => e.EligibilityNotes).HasMaxLength(500);
        builder.Property(e => e.AllowedMembershipTypeIds).HasMaxLength(500);

        builder.HasIndex(e => new { e.TenantId, e.Status });
        builder.HasIndex(e => new { e.TenantId, e.BranchId });
        builder.HasIndex(e => new { e.TenantId, e.StartDateTimeUtc });

        builder.HasOne(e => e.Branch)
            .WithMany()
            .HasForeignKey(e => e.BranchId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class EventRegistrationConfiguration : IEntityTypeConfiguration<EventRegistration>
{
    public void Configure(EntityTypeBuilder<EventRegistration> builder)
    {
        builder.ToTable("EventRegistrations", "events");
        builder.HasKey(er => er.Id);
        builder.Property(er => er.Status).IsRequired().HasMaxLength(50);
        builder.Property(er => er.CancellationReason).HasMaxLength(500);
        builder.Property(er => er.Notes).HasMaxLength(500);

        builder.HasIndex(er => new { er.TenantId, er.LibraryEventId, er.MemberId });
        builder.HasIndex(er => new { er.TenantId, er.MemberId });
        builder.HasIndex(er => new { er.TenantId, er.Status });

        builder.HasOne(er => er.LibraryEvent)
            .WithMany(e => e.Registrations)
            .HasForeignKey(er => er.LibraryEventId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(er => er.Member)
            .WithMany()
            .HasForeignKey(er => er.MemberId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class EventAttendanceConfiguration : IEntityTypeConfiguration<EventAttendance>
{
    public void Configure(EntityTypeBuilder<EventAttendance> builder)
    {
        builder.ToTable("EventAttendances", "events");
        builder.HasKey(ea => ea.Id);
        builder.Property(ea => ea.Notes).HasMaxLength(500);

        builder.HasIndex(ea => new { ea.TenantId, ea.LibraryEventId });
        builder.HasIndex(ea => new { ea.TenantId, ea.MemberId });

        builder.HasOne(ea => ea.LibraryEvent)
            .WithMany(e => e.AttendanceRecords)
            .HasForeignKey(ea => ea.LibraryEventId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ea => ea.Member)
            .WithMany()
            .HasForeignKey(ea => ea.MemberId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ReadingProgramConfiguration : IEntityTypeConfiguration<ReadingProgram>
{
    public void Configure(EntityTypeBuilder<ReadingProgram> builder)
    {
        builder.ToTable("ReadingPrograms", "events");
        builder.HasKey(rp => rp.Id);
        builder.Property(rp => rp.Title).IsRequired().HasMaxLength(250);
        builder.Property(rp => rp.GoalType).IsRequired().HasMaxLength(50);
        builder.Property(rp => rp.Status).IsRequired().HasMaxLength(50);

        builder.HasIndex(rp => new { rp.TenantId, rp.Status });
        builder.HasIndex(rp => new { rp.TenantId, rp.StartDateUtc, rp.EndDateUtc });

        builder.HasOne(rp => rp.Branch)
            .WithMany()
            .HasForeignKey(rp => rp.BranchId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public class ReadingProgramEnrollmentConfiguration : IEntityTypeConfiguration<ReadingProgramEnrollment>
{
    public void Configure(EntityTypeBuilder<ReadingProgramEnrollment> builder)
    {
        builder.ToTable("ReadingProgramEnrollments", "events");
        builder.HasKey(rpe => rpe.Id);
        builder.Property(rpe => rpe.Status).IsRequired().HasMaxLength(50);

        builder.HasIndex(rpe => new { rpe.TenantId, rpe.ReadingProgramId, rpe.MemberId });
        builder.HasIndex(rpe => new { rpe.TenantId, rpe.MemberId });

        builder.HasOne(rpe => rpe.ReadingProgram)
            .WithMany(rp => rp.Enrollments)
            .HasForeignKey(rpe => rpe.ReadingProgramId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(rpe => rpe.Member)
            .WithMany()
            .HasForeignKey(rpe => rpe.MemberId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ReadingProgressLogConfiguration : IEntityTypeConfiguration<ReadingProgressLog>
{
    public void Configure(EntityTypeBuilder<ReadingProgressLog> builder)
    {
        builder.ToTable("ReadingProgressLogs", "events");
        builder.HasKey(rpl => rpl.Id);
        builder.Property(rpl => rpl.BookTitle).IsRequired().HasMaxLength(250);
        builder.Property(rpl => rpl.AuthorName).HasMaxLength(200);
        builder.Property(rpl => rpl.Notes).HasMaxLength(500);

        builder.HasIndex(rpl => new { rpl.TenantId, rpl.ReadingProgramEnrollmentId });
        builder.HasIndex(rpl => new { rpl.TenantId, rpl.MemberId });

        builder.HasOne(rpl => rpl.Enrollment)
            .WithMany(e => e.ProgressLogs)
            .HasForeignKey(rpl => rpl.ReadingProgramEnrollmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(rpl => rpl.Member)
            .WithMany()
            .HasForeignKey(rpl => rpl.MemberId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
