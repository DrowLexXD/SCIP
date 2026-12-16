-- SCIP: instalación en una base vacía. MySQL 8 / MariaDB 10.4 (XAMPP).
-- Importar una sola vez desde phpMyAdmin. No elimina bases ni tablas existentes.
CREATE DATABASE IF NOT EXISTS scipdb CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE scipdb;
SET NAMES utf8mb4;

CREATE TABLE usuario (
 idUsuario INT AUTO_INCREMENT PRIMARY KEY,
 Nombre VARCHAR(128) NOT NULL,
 `Contraseña` VARCHAR(255) NOT NULL DEFAULT '',
 Rol VARCHAR(30) NOT NULL,
 estado VARCHAR(10) NOT NULL DEFAULT 'Activo'
) ENGINE=InnoDB;

CREATE TABLE laboratorios (
 IdLaboratorio INT AUTO_INCREMENT PRIMARY KEY,
 clave VARCHAR(20) NOT NULL UNIQUE,
 Nombre VARCHAR(60) NOT NULL,
 Descripcion VARCHAR(255) NOT NULL DEFAULT '',
 ubicacion VARCHAR(150) NOT NULL DEFAULT '',
 capacidad INT NOT NULL DEFAULT 0 CHECK (capacidad >= 0),
 encargado VARCHAR(100) NOT NULL DEFAULT '',
 estado VARCHAR(10) NOT NULL DEFAULT 'Activo'
) ENGINE=InnoDB;

CREATE TABLE laboratorista (
 idLaboratorista INT AUTO_INCREMENT PRIMARY KEY,
 numEmpleado VARCHAR(20) NOT NULL UNIQUE,
 Nombre VARCHAR(100) NOT NULL,
 Correo VARCHAR(150) NOT NULL DEFAULT '',
 Turno ENUM('Matutino','Vespertino') NOT NULL,
 idUsuario INT NULL UNIQUE,
 idLaboratorio INT NOT NULL,
 estado VARCHAR(10) NOT NULL DEFAULT 'Activo',
 FOREIGN KEY (idUsuario) REFERENCES usuario(idUsuario),
 FOREIGN KEY (idLaboratorio) REFERENCES laboratorios(IdLaboratorio)
) ENGINE=InnoDB;

CREATE TABLE alumno (
 idAlumno INT AUTO_INCREMENT PRIMARY KEY,
 Matricula VARCHAR(20) NOT NULL UNIQUE,
 Nombre VARCHAR(100) NOT NULL,
 Direccion VARCHAR(150) NOT NULL DEFAULT '',
 Telefono VARCHAR(20) NOT NULL DEFAULT '',
 Sexo VARCHAR(15) NOT NULL DEFAULT '',
 Carrera VARCHAR(100) NOT NULL,
 Grupo VARCHAR(20) NOT NULL,
 correo VARCHAR(150) NOT NULL DEFAULT '',
 estado VARCHAR(10) NOT NULL DEFAULT 'Activo',
 idUsuario INT NULL UNIQUE,
 FOREIGN KEY (idUsuario) REFERENCES usuario(idUsuario)
) ENGINE=InnoDB;

CREATE TABLE materiales (
 idMateriales INT AUTO_INCREMENT PRIMARY KEY,
 clave VARCHAR(30) NOT NULL UNIQUE,
 Nombre VARCHAR(100) NOT NULL,
 Descripcion VARCHAR(255) NOT NULL DEFAULT '',
 categoria VARCHAR(100) NOT NULL DEFAULT '',
 CostoDevolucion DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (CostoDevolucion >= 0),
 fotografia MEDIUMBLOB NULL,
 estado VARCHAR(10) NOT NULL DEFAULT 'Activo'
) ENGINE=InnoDB;

CREATE TABLE ejemplares (
 idEjemplar INT AUTO_INCREMENT PRIMARY KEY,
 numEjemplar VARCHAR(50) NOT NULL,
 idMateriales INT NOT NULL,
 FechaCompra DATE NOT NULL,
 FechaRegistro DATE NOT NULL,
 Status TINYINT NOT NULL DEFAULT 1 CHECK (Status IN (0,1)),
 Prestado TINYINT NOT NULL DEFAULT 0 CHECK (Prestado IN (0,1)),
 idLaboratorio INT NOT NULL,
 UNIQUE KEY uq_ejemplar (idMateriales,numEjemplar),
 FOREIGN KEY (idMateriales) REFERENCES materiales(idMateriales),
 FOREIGN KEY (idLaboratorio) REFERENCES laboratorios(IdLaboratorio)
) ENGINE=InnoDB;

CREATE TABLE prestamos (
 idPrestamo INT AUTO_INCREMENT PRIMARY KEY,
 idAlumno INT NOT NULL,
 idLaboratorista INT NOT NULL,
 idLaboratorio INT NOT NULL,
 Status VARCHAR(30) NOT NULL DEFAULT 'ACTIVO',
 Observaciones TEXT NOT NULL,
 fechaPrestamo DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
 fechaDevolucion DATE NOT NULL COMMENT 'Fecha prevista',
 fechaDevolucionReal DATETIME NULL,
 FOREIGN KEY (idAlumno) REFERENCES alumno(idAlumno),
 FOREIGN KEY (idLaboratorista) REFERENCES laboratorista(idLaboratorista),
 FOREIGN KEY (idLaboratorio) REFERENCES laboratorios(IdLaboratorio),
 INDEX ix_prestamos_estado_fecha (Status,fechaDevolucion)
) ENGINE=InnoDB;

CREATE TABLE detalleprestamo (
 idPrestamo INT NOT NULL,
 idEjemplar INT NOT NULL,
 Observaciones TEXT NOT NULL,
 condicion ENUM('Prestado','Buen estado','Dañado','Perdido') NOT NULL DEFAULT 'Prestado',
 costo DECIMAL(10,2) NOT NULL DEFAULT 0,
 PRIMARY KEY (idPrestamo,idEjemplar),
 FOREIGN KEY (idPrestamo) REFERENCES prestamos(idPrestamo),
 FOREIGN KEY (idEjemplar) REFERENCES ejemplares(idEjemplar)
) ENGINE=InnoDB;

CREATE TABLE devoluciones (
 idDevolucion INT AUTO_INCREMENT PRIMARY KEY,
 idPrestamo INT NOT NULL,
 idLaboratorista INT NOT NULL,
 fecha DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
 observaciones TEXT NOT NULL,
 FOREIGN KEY (idPrestamo) REFERENCES prestamos(idPrestamo),
 FOREIGN KEY (idLaboratorista) REFERENCES laboratorista(idLaboratorista)
) ENGINE=InnoDB;

CREATE TABLE detalledevolucion (
 idDevolucion INT NOT NULL,
 idPrestamo INT NOT NULL,
 idEjemplar INT NOT NULL,
 condicion ENUM('Buen estado','Dañado','Perdido') NOT NULL,
 PRIMARY KEY (idDevolucion,idEjemplar),
 UNIQUE KEY uq_devolucion_ejemplar (idPrestamo,idEjemplar),
 FOREIGN KEY (idDevolucion) REFERENCES devoluciones(idDevolucion),
 FOREIGN KEY (idPrestamo,idEjemplar) REFERENCES detalleprestamo(idPrestamo,idEjemplar)
) ENGINE=InnoDB;

CREATE TABLE coberturas (
 idCobertura INT AUTO_INCREMENT PRIMARY KEY,
 idPrestamo INT NOT NULL UNIQUE,
 idLaboratorista INT NOT NULL,
 fecha DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
 monto DECIMAL(10,2) NOT NULL CHECK (monto >= 0),
 observaciones TEXT NOT NULL,
 FOREIGN KEY (idPrestamo) REFERENCES prestamos(idPrestamo),
 FOREIGN KEY (idLaboratorista) REFERENCES laboratorista(idLaboratorista)
) ENGINE=InnoDB;

-- Usuarios de acceso (Nombre = usuario). Alumnos: usuario = matrícula. Laboratoristas: usuario = numEmpleado. Contraseña asignada por admin.
INSERT INTO usuario (Nombre, `Contraseña`, Rol, estado) VALUES
 ('admin', 'Admin123', 'Administrador', 'Activo'),
 ('LAB-001', 'Lab123', 'Laboratorista', 'Activo'),
 ('A01234567', 'Alumno123', 'Alumno', 'Activo');

INSERT INTO laboratorios (clave, Nombre) VALUES ('ELEC', 'Electrónica');

INSERT INTO laboratorista (numEmpleado, Nombre, Correo, Turno, idUsuario, idLaboratorio, estado)
VALUES ('LAB-001', 'Laboratorista Uno', 'lab1@scip.local', 'Matutino', 2, 1, 'Activo');

INSERT INTO alumno (Matricula, Nombre, Carrera, Grupo, correo, estado, idUsuario)
VALUES ('A01234567', 'Alumno Uno', 'Ingeniería', 'A1', 'alumno1@scip.local', 'Activo', 3);
