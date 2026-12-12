using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Obligatorio.Data;

var builder = WebApplication.CreateBuilder(args);

var culture = new CultureInfo("es-UY");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(culture);
    options.SupportedCultures = new[] { culture };
    options.SupportedUICultures = new[] { culture };
});
builder.Services.AddDbContext<ObligatorioDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ObligatorioDbContext>();
    dbContext.Database.EnsureCreated();
    dbContext.Database.ExecuteSqlRaw("""
        IF OBJECT_ID(N'[dbo].[Evento]', N'U') IS NULL
        BEGIN
            CREATE TABLE [dbo].[Evento]
            (
                [IdEvento] int NOT NULL IDENTITY,
                [Nombre] nvarchar(100) NOT NULL,
                [Ubicacion] nvarchar(150) NOT NULL,
                [FechaInicio] datetime2 NOT NULL,
                [FechaFin] datetime2 NOT NULL,
                [CantidadAsistentes] int NOT NULL,
                CONSTRAINT [PK_Evento] PRIMARY KEY ([IdEvento])
            );
        END;
        """);
    dbContext.Database.ExecuteSqlRaw("""
        IF OBJECT_ID(N'[dbo].[Contratacion]', N'U') IS NULL
        BEGIN
            CREATE TABLE [dbo].[Contratacion]
            (
                [IdContratacion] int NOT NULL IDENTITY,
                [FechaContratacion] datetime2 NOT NULL,
                [FechaInicio] datetime2 NOT NULL,
                [FechaFin] datetime2 NOT NULL,
                [ImporteTotal] decimal(18,2) NOT NULL,
                CONSTRAINT [PK_Contratacion] PRIMARY KEY ([IdContratacion])
            );
        END;

        IF OBJECT_ID(N'[dbo].[Pago]', N'U') IS NULL
        BEGIN
            CREATE TABLE [dbo].[Pago]
            (
                [IdPago] int NOT NULL IDENTITY,
                [Importe] decimal(18,2) NOT NULL,
                [MedioPago] nvarchar(100) NOT NULL,
                [IdContratacion] int NOT NULL,
                CONSTRAINT [PK_Pago] PRIMARY KEY ([IdPago]),
                CONSTRAINT [FK_Pago_Contratacion_IdContratacion]
                    FOREIGN KEY ([IdContratacion]) REFERENCES [dbo].[Contratacion] ([IdContratacion])
                    ON DELETE CASCADE
            );
        END;

        IF OBJECT_ID(N'[dbo].[CargoAdicional]', N'U') IS NULL
        BEGIN
            CREATE TABLE [dbo].[CargoAdicional]
            (
                [IdCargo] int NOT NULL IDENTITY,
                [Motivo] nvarchar(200) NOT NULL,
                [Importe] decimal(18,2) NOT NULL,
                [IdContratacion] int NOT NULL,
                CONSTRAINT [PK_CargoAdicional] PRIMARY KEY ([IdCargo]),
                CONSTRAINT [FK_CargoAdicional_Contratacion_IdContratacion]
                    FOREIGN KEY ([IdContratacion]) REFERENCES [dbo].[Contratacion] ([IdContratacion])
                    ON DELETE CASCADE
            );
        END;

        IF OBJECT_ID(N'[dbo].[Deposito]', N'U') IS NULL
        BEGIN
            CREATE TABLE [dbo].[Deposito]
            (
                [IdDeposito] int NOT NULL IDENTITY,
                [NombreEquipo] nvarchar(150) NOT NULL,
                [Stock] int NOT NULL,
                CONSTRAINT [PK_Deposito] PRIMARY KEY ([IdDeposito])
            );
        END;

        IF OBJECT_ID(N'[dbo].[Devolucion]', N'U') IS NULL
        BEGIN
            CREATE TABLE [dbo].[Devolucion]
            (
                [IdDevolucion] int NOT NULL IDENTITY,
                [IdDeposito] int NOT NULL,
                [FechaDevolucion] datetime2 NOT NULL,
                [Observaciones] nvarchar(500) NOT NULL,
                CONSTRAINT [PK_Devolucion] PRIMARY KEY ([IdDevolucion]),
                CONSTRAINT [FK_Devolucion_Deposito_IdDeposito]
                    FOREIGN KEY ([IdDeposito]) REFERENCES [dbo].[Deposito] ([IdDeposito])
            );
        END;

        IF OBJECT_ID(N'[dbo].[DetalleContratacion]', N'U') IS NULL
        BEGIN
            CREATE TABLE [dbo].[DetalleContratacion]
            (
                [IdDetalle] int NOT NULL IDENTITY,
                [IdContratacion] int NOT NULL,
                [Cantidad] int NOT NULL,
                [PrecioUnitario] decimal(18,2) NOT NULL,
                [Subtotal] decimal(18,2) NOT NULL,
                CONSTRAINT [PK_DetalleContratacion] PRIMARY KEY ([IdDetalle]),
                CONSTRAINT [FK_DetalleContratacion_Contratacion_IdContratacion]
                    FOREIGN KEY ([IdContratacion]) REFERENCES [dbo].[Contratacion] ([IdContratacion])
                    ON DELETE CASCADE
            );
        END;

        IF OBJECT_ID(N'[dbo].[AsignacionUnidad]', N'U') IS NULL
        BEGIN
            CREATE TABLE [dbo].[AsignacionUnidad]
            (
                [IdAsignacion] int NOT NULL IDENTITY,
                [FechaAsignacion] datetime2 NOT NULL,
                [Unidad] nvarchar(150) NOT NULL,
                [SustituirUnidad] bit NOT NULL,
                CONSTRAINT [PK_AsignacionUnidad] PRIMARY KEY ([IdAsignacion])
            );
        END;

        IF OBJECT_ID(N'[dbo].[Organizacion]', N'U') IS NULL
        BEGIN
            CREATE TABLE [dbo].[Organizacion]
            (
                [IdOrganizacion] int NOT NULL IDENTITY,
                [NombreOrganizacion] nvarchar(150) NOT NULL,
                [Identificacion] nvarchar(30) NOT NULL,
                CONSTRAINT [PK_Organizacion] PRIMARY KEY ([IdOrganizacion])
            );
        END;

        IF OBJECT_ID(N'[dbo].[Empresa]', N'U') IS NULL
        BEGIN
            CREATE TABLE [dbo].[Empresa]
            (
                [IdEmpresa] int NOT NULL IDENTITY,
                [RazonSocial] nvarchar(150) NOT NULL,
                [RUT] nvarchar(20) NOT NULL,
                CONSTRAINT [PK_Empresa] PRIMARY KEY ([IdEmpresa])
            );
        END;
        """);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRequestLocalization();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
