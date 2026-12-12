CREATE DATABASE Obligatorio_P2;
GO
USE Obligatorio_P2;
GO

CREATE TABLE Clientes (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Apellido NVARCHAR(100) NOT NULL,
    Direccion NVARCHAR(200) NOT NULL,
    Telefono NVARCHAR(50) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    Documento NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE TiposEquipamiento (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(250) NOT NULL,
    Caracteristicas NVARCHAR(250) NOT NULL,
    PrecioAlquiler DECIMAL(10,2) NOT NULL,
    ModalidadControl NVARCHAR(50) NOT NULL
);

CREATE TABLE Equipamientos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(250) NOT NULL,
    IdTipoEquipamiento INT NOT NULL,
    FOREIGN KEY (IdTipoEquipamiento) REFERENCES TiposEquipamiento(Id)
);

CREATE TABLE Stock (
    Id INT PRIMARY KEY IDENTITY(1,1),
    IdTipoEquipamiento INT NOT NULL UNIQUE,
    CantidadTotal INT NOT NULL,
    CantidadDisponible INT NOT NULL,
    FOREIGN KEY (IdTipoEquipamiento) REFERENCES TiposEquipamiento(Id)
);

CREATE TABLE Solicitudes (
    Id INT PRIMARY KEY IDENTITY(1,1),
    IdCliente INT NOT NULL,
    FechaSolicitud DATE NOT NULL,
    Estado NVARCHAR(50) NOT NULL,
    FOREIGN KEY (IdCliente) REFERENCES Clientes(Id)
);

CREATE TABLE Eventos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(150) NOT NULL,
    Fecha DATE NOT NULL,
    Descripcion NVARCHAR(250) NULL
);

CREATE TABLE Contrataciones (
    Id INT PRIMARY KEY IDENTITY(1,1),
    IdCliente INT NOT NULL,
    IdSolicitud INT NULL,
    IdEvento INT NULL,
    FechaContratacion DATE NOT NULL,
    FechaInicio DATE NOT NULL,
    FechaFin DATE NOT NULL,
    ImporteTotal DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (IdCliente) REFERENCES Clientes(Id),
    FOREIGN KEY (IdSolicitud) REFERENCES Solicitudes(Id),
    FOREIGN KEY (IdEvento) REFERENCES Eventos(Id)
);

CREATE TABLE DetallesContratacion (
    Id INT PRIMARY KEY IDENTITY(1,1),
    IdContratacion INT NOT NULL,
    IdTipoEquipamiento INT NOT NULL,
    Cantidad INT NOT NULL,
    PrecioUnitario DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (IdContratacion) REFERENCES Contrataciones(Id),
    FOREIGN KEY (IdTipoEquipamiento) REFERENCES TiposEquipamiento(Id)
);

CREATE TABLE Pagos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    IdContratacion INT NOT NULL,
    FechaPago DATE NOT NULL,
    Monto DECIMAL(10,2) NOT NULL,
    MetodoPago NVARCHAR(50) NOT NULL,
    FOREIGN KEY (IdContratacion) REFERENCES Contrataciones(Id)
);

CREATE TABLE CargosAdicionales (
    Id INT PRIMARY KEY IDENTITY(1,1),
    IdContratacion INT NOT NULL,
    Descripcion NVARCHAR(250) NOT NULL,
    Monto DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (IdContratacion) REFERENCES Contrataciones(Id)
);

CREATE TABLE Depositos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    IdContratacion INT NOT NULL,
    Monto DECIMAL(10,2) NOT NULL,
    FechaDeposito DATE NOT NULL,
    Devuelto BIT NOT NULL DEFAULT 0,
    FOREIGN KEY (IdContratacion) REFERENCES Contrataciones(Id)
);

CREATE TABLE Devoluciones (
    Id INT PRIMARY KEY IDENTITY(1,1),
    IdContratacion INT NOT NULL,
    FechaDevolucion DATE NOT NULL,
    Estado NVARCHAR(100) NOT NULL,
    Observaciones NVARCHAR(250) NULL,
    FOREIGN KEY (IdContratacion) REFERENCES Contrataciones(Id)
);