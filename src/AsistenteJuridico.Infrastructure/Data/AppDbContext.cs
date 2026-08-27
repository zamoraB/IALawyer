using AsistenteJuridico.Infrastructure.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AsistenteJuridico.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Source> Sources => Set<Source>();
    public DbSet<SourceRule> SourceRules => Set<SourceRule>();
    public DbSet<QueryLog> QueryLogs => Set<QueryLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Source>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Url).IsRequired();
            e.Property(x => x.Category).HasMaxLength(50).IsRequired();
            e.Property(x => x.ParserType).HasMaxLength(50).IsRequired();
        });

        modelBuilder.Entity<SourceRule>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.LegalArea).HasMaxLength(50).IsRequired();
            e.HasOne(x => x.Source)
             .WithMany(x => x.Rules)
             .HasForeignKey(x => x.SourceId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<QueryLog>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.UserId).IsRequired();
            e.Property(x => x.CaseText).IsRequired();
        });

        SeedSources(modelBuilder);
    }

    private static void SeedSources(ModelBuilder modelBuilder)
    {
        var scijNormativaId = Guid.Parse("a1b2c3d4-0001-0001-0001-000000000001");
        var scijJurisprudenciaId = Guid.Parse("a1b2c3d4-0001-0001-0001-000000000002");
        var poderJudicialId = Guid.Parse("a1b2c3d4-0001-0001-0001-000000000003");

        modelBuilder.Entity<Source>().HasData(
            new Source { Id = scijNormativaId, Name = "SCIJ - Normativa", Url = "https://pgrweb.go.cr/scij/", Category = "Normativa", Enabled = true, Priority = 1, ParserType = "SCIJ" },
            new Source { Id = scijJurisprudenciaId, Name = "SCIJ - Jurisprudencia", Url = "https://pgrweb.go.cr/scij/", Category = "Jurisprudencia", Enabled = true, Priority = 2, ParserType = "SCIJ" },
            new Source { Id = poderJudicialId, Name = "Poder Judicial", Url = "https://www.poder-judicial.go.cr/", Category = "Jurisprudencia", Enabled = true, Priority = 3, ParserType = "PoderJudicial" }
        );

        modelBuilder.Entity<SourceRule>().HasData(
            // Penal
            new SourceRule { Id = Guid.Parse("c0000001-0000-0000-0000-000000000001"), SourceId = scijNormativaId, LegalArea = "Penal" },
            new SourceRule { Id = Guid.Parse("c0000001-0000-0000-0000-000000000002"), SourceId = scijJurisprudenciaId, LegalArea = "Penal" },
            new SourceRule { Id = Guid.Parse("c0000001-0000-0000-0000-000000000003"), SourceId = poderJudicialId, LegalArea = "Penal" },
            // Civil
            new SourceRule { Id = Guid.Parse("c0000002-0000-0000-0000-000000000001"), SourceId = scijNormativaId, LegalArea = "Civil" },
            new SourceRule { Id = Guid.Parse("c0000002-0000-0000-0000-000000000002"), SourceId = scijJurisprudenciaId, LegalArea = "Civil" },
            new SourceRule { Id = Guid.Parse("c0000002-0000-0000-0000-000000000003"), SourceId = poderJudicialId, LegalArea = "Civil" },
            // Laboral
            new SourceRule { Id = Guid.Parse("c0000003-0000-0000-0000-000000000001"), SourceId = scijNormativaId, LegalArea = "Laboral" },
            new SourceRule { Id = Guid.Parse("c0000003-0000-0000-0000-000000000002"), SourceId = scijJurisprudenciaId, LegalArea = "Laboral" },
            new SourceRule { Id = Guid.Parse("c0000003-0000-0000-0000-000000000003"), SourceId = poderJudicialId, LegalArea = "Laboral" },
            // Familia
            new SourceRule { Id = Guid.Parse("c0000004-0000-0000-0000-000000000001"), SourceId = scijNormativaId, LegalArea = "Familia" },
            new SourceRule { Id = Guid.Parse("c0000004-0000-0000-0000-000000000002"), SourceId = scijJurisprudenciaId, LegalArea = "Familia" },
            new SourceRule { Id = Guid.Parse("c0000004-0000-0000-0000-000000000003"), SourceId = poderJudicialId, LegalArea = "Familia" },
            // Tributario
            new SourceRule { Id = Guid.Parse("c0000005-0000-0000-0000-000000000001"), SourceId = scijNormativaId, LegalArea = "Tributario" },
            new SourceRule { Id = Guid.Parse("c0000005-0000-0000-0000-000000000002"), SourceId = scijJurisprudenciaId, LegalArea = "Tributario" },
            new SourceRule { Id = Guid.Parse("c0000005-0000-0000-0000-000000000003"), SourceId = poderJudicialId, LegalArea = "Tributario" },
            // Administrativo
            new SourceRule { Id = Guid.Parse("c0000006-0000-0000-0000-000000000001"), SourceId = scijNormativaId, LegalArea = "Administrativo" },
            new SourceRule { Id = Guid.Parse("c0000006-0000-0000-0000-000000000002"), SourceId = scijJurisprudenciaId, LegalArea = "Administrativo" },
            new SourceRule { Id = Guid.Parse("c0000006-0000-0000-0000-000000000003"), SourceId = poderJudicialId, LegalArea = "Administrativo" }
        );
    }
}
