using FinancialMonitoring.Core.Models;
using FinancialMonitoring.Data.DB;
using FinancialMonitoring.Service.Implementation;
using FinancialMonitoring.Service.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FinancialMonitoring;

public static class Startup
{
    public static IServiceProvider? Services { get; private set; }

    public static void Init()
    {
        var host = Host.CreateDefaultBuilder()
                       .ConfigureServices(WireupServices)
                       .Build();
        Services = host.Services;

        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        dbContext.Database.EnsureCreated();
        SeedInitialData(dbContext);
    }

    private static void SeedInitialData(AppDbContext context)
    {
        if (context.Users.Any())
        {
            return;
        }

        string adminPassword = "admin123";
        string adminPasswordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword);
        Console.WriteLine($"[SEED] Admin password: {adminPassword}");
        Console.WriteLine($"[SEED] Admin hash: {adminPasswordHash}");
        bool adminTest = BCrypt.Net.BCrypt.Verify(adminPassword, adminPasswordHash);
        Console.WriteLine($"[SEED] Admin hash verification test: {adminTest}");
        
        string pmPassword = "pm123";
        string pmPasswordHash = BCrypt.Net.BCrypt.HashPassword(pmPassword);
        
        string financePassword = "finance123";
        string financePasswordHash = BCrypt.Net.BCrypt.HashPassword(financePassword);

        var adminUser = new User
        {
            Email = "admin@noras.com",
            Username = "admin",
            FirstName = "Admin",
            LastName = "User",
            PasswordHash = adminPasswordHash,
            Role = UserRole.Admin,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var pmUser = new User
        {
            Email = "pm@noras.com",
            Username = "projectmanager",
            FirstName = "Project",
            LastName = "Manager",
            PasswordHash = pmPasswordHash,
            Role = UserRole.ProjectManager,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var financeUser = new User
        {
            Email = "finance@noras.com",
            Username = "finance",
            FirstName = "Finance",
            LastName = "User",
            PasswordHash = financePasswordHash,
            Role = UserRole.Finance,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.AddRange(adminUser, pmUser, financeUser);
        context.SaveChanges();

        var project1 = new Project
        {
            Name = "Medical Device Development",
            Description = "Development of new medical device with regulatory compliance",
            TotalBudget = 250000,
            StartDate = DateTime.UtcNow.AddMonths(-3),
            Status = ProjectStatus.Active,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = adminUser.Id
        };

        var project2 = new Project
        {
            Name = "Clinical Trial Management",
            Description = "Phase II clinical trial management and monitoring",
            TotalBudget = 150000,
            StartDate = DateTime.UtcNow.AddMonths(-2),
            Status = ProjectStatus.Active,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = adminUser.Id
        };

        var project3 = new Project
        {
            Name = "Quality System Upgrade",
            Description = "ISO 13485 quality management system implementation",
            TotalBudget = 75000,
            StartDate = DateTime.UtcNow.AddMonths(-1),
            Status = ProjectStatus.Planning,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = adminUser.Id
        };

        context.Projects.AddRange(project1, project2, project3);
        context.SaveChanges();

        var projectUser1 = new ProjectUser
        {
            ProjectId = project1.Id,
            UserId = adminUser.Id,
            AssignedAt = DateTime.UtcNow,
            AssignedByUserId = adminUser.Id
        };

        var projectUser2 = new ProjectUser
        {
            ProjectId = project1.Id,
            UserId = pmUser.Id,
            AssignedAt = DateTime.UtcNow,
            AssignedByUserId = adminUser.Id
        };

        var projectUser3 = new ProjectUser
        {
            ProjectId = project2.Id,
            UserId = adminUser.Id,
            AssignedAt = DateTime.UtcNow,
            AssignedByUserId = adminUser.Id
        };

        var projectUser4 = new ProjectUser
        {
            ProjectId = project3.Id,
            UserId = adminUser.Id,
            AssignedAt = DateTime.UtcNow,
            AssignedByUserId = adminUser.Id
        };

        context.ProjectUsers.AddRange(projectUser1, projectUser2, projectUser3, projectUser4);
        context.SaveChanges();

        var devHours1 = new DevelopmentHourEntry
        {
            ProjectId = project1.Id,
            Department = "Engineering",
            Category = "Design & Development",
            PlannedHours = 500,
            UsedHours = 320,
            HourlyRate = 90,
            Month = DateTime.UtcNow.AddMonths(-1),
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = adminUser.Id
        };

        var devHours2 = new DevelopmentHourEntry
        {
            ProjectId = project1.Id,
            Department = "Quality Assurance",
            Category = "Testing & Validation",
            PlannedHours = 200,
            UsedHours = 150,
            HourlyRate = 85,
            Month = DateTime.UtcNow.AddMonths(-1),
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = adminUser.Id
        };

        context.DevelopmentHourEntries.AddRange(devHours1, devHours2);
        context.SaveChanges();

        var externalService1 = new ExternalService
        {
            ProjectId = project1.Id,
            VendorName = "BioTest Labs",
            ServiceType = "Biocompatibility Testing",
            EstimatedCost = 25000,
            ActualCost = 23500,
            InvoiceReference = "INV-2024-001",
            ServiceDate = DateTime.UtcNow.AddMonths(-2),
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = adminUser.Id
        };

        var externalService2 = new ExternalService
        {
            ProjectId = project1.Id,
            VendorName = "MedCert Inc",
            ServiceType = "IEC 60601 Testing",
            EstimatedCost = 18000,
            ActualCost = 18000,
            InvoiceReference = "INV-2024-002",
            ServiceDate = DateTime.UtcNow.AddMonths(-1),
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = adminUser.Id
        };

        context.ExternalServices.AddRange(externalService1, externalService2);
        context.SaveChanges();

        var prototyping1 = new PrototypingCost
        {
            ProjectId = project1.Id,
            ItemName = "3D Printed Prototype - Housing",
            Quantity = 5,
            UnitCost = 450,
            TotalCost = 2250,
            OrderDate = DateTime.UtcNow.AddMonths(-2),
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = adminUser.Id
        };

        var prototyping2 = new PrototypingCost
        {
            ProjectId = project1.Id,
            ItemName = "PCB Fabrication",
            Quantity = 10,
            UnitCost = 125,
            TotalCost = 1250,
            OrderDate = DateTime.UtcNow.AddMonths(-1),
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = adminUser.Id
        };

        context.PrototypingCosts.AddRange(prototyping1, prototyping2);
        context.SaveChanges();

        var inventory1 = new InventoryUsage
        {
            ProjectId = project1.Id,
            ItemName = "Electronic Components",
            InternalUnitCost = 15.50m,
            QuantityUsed = 250,
            TotalCost = 3875,
            UsageDate = DateTime.UtcNow.AddMonths(-1),
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = adminUser.Id
        };

        var inventory2 = new InventoryUsage
        {
            ProjectId = project1.Id,
            ItemName = "Medical Grade Plastics",
            InternalUnitCost = 8.75m,
            QuantityUsed = 100,
            TotalCost = 875,
            UsageDate = DateTime.UtcNow.AddMonths(-1),
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = adminUser.Id
        };

        context.InventoryUsages.AddRange(inventory1, inventory2);
        context.SaveChanges();

        var milestone1 = new Milestone
        {
            ProjectId = project1.Id,
            Title = "Design Freeze",
            Description = "Complete design specifications and freeze design",
            DueDate = DateTime.UtcNow.AddMonths(-2),
            ActualCompletionDate = DateTime.UtcNow.AddMonths(-2).AddDays(3),
            ResponsibleUserId = pmUser.Id,
            Status = MilestoneStatus.Complete,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = adminUser.Id
        };

        var milestone2 = new Milestone
        {
            ProjectId = project1.Id,
            Title = "Prototype Testing Complete",
            Description = "Complete all prototype testing and validation",
            DueDate = DateTime.UtcNow.AddDays(15),
            ResponsibleUserId = pmUser.Id,
            Status = MilestoneStatus.OnTrack,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = adminUser.Id
        };

        var milestone3 = new Milestone
        {
            ProjectId = project1.Id,
            Title = "Regulatory Submission",
            Description = "Submit regulatory documentation to FDA",
            DueDate = DateTime.UtcNow.AddMonths(2),
            ResponsibleUserId = pmUser.Id,
            Status = MilestoneStatus.OnTrack,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = adminUser.Id
        };

        context.Milestones.AddRange(milestone1, milestone2, milestone3);
        context.SaveChanges();
    }

    private static void WireupServices(IServiceCollection services)
    {
        services.AddWpfBlazorWebView();

#if DEBUG
        services.AddBlazorWebViewDeveloperTools();
#endif

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite("Data Source=FinancialMonitoring.db"));

        services.AddScoped<IAuthService, AuthService>();
        services.AddSingleton<AuthStateService>();
        services.AddSingleton<ProjectStateService>();
        
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IDevelopmentHourService, DevelopmentHourService>();
        services.AddScoped<IExternalServiceService, ExternalServiceService>();
        services.AddScoped<IPrototypingService, PrototypingService>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<IMilestoneService, MilestoneService>();
        services.AddScoped<IMonthlyReportService, MonthlyReportService>();
        services.AddScoped<IUserManagementService, UserManagementService>();
    }
}
