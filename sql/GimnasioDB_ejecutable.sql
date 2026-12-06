/* =====================================================================================
   PROYECTO: SISTEMA DE GESTIÓN DE GIMNASIO  (Taller de Base de Datos - ACT-U6-2)
   Base de datos: GimnasioDB  -  Microsoft SQL Server

   Integrantes del equipo:
     - Aguirre Franco Jesús Antonio    (Catálogo SOCIO)
     - Díaz Romero Diego Alonso        (Catálogo MEMBRESIAS)
     - Aguilar Corrales Jesús Antonio  (Catálogo ENTRENADORES, movimientos PAGOS y
                                        ASIGNACION_ENTRENADOR, usuarios del sistema
                                        e integración)

   Contenido:
     1. Creación de la base de datos y uso
     2. Creación de tablas
     3. Reglas de integridad (y datos iniciales)
     4. Funciones
     5. Transacciones
     6. Vistas
     7. Procedimientos almacenados
     8. Triggers
   ===================================================================================== */


/* =====================================================================================
   1. CREACIÓN DE LA BASE DE DATOS Y USO
   ===================================================================================== */
USE master;
GO
IF DB_ID('GimnasioDB') IS NOT NULL
BEGIN
    ALTER DATABASE GimnasioDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE GimnasioDB;
END
GO
CREATE DATABASE GimnasioDB;
GO
USE GimnasioDB;
GO
SET DATEFORMAT ymd;
GO


/* =====================================================================================
   2. CREACIÓN DE TABLAS
   Primero los catálogos (SOCIO, MEMBRESIAS, ENTRENADORES), después los movimientos
   (PAGOS, ASIGNACION_ENTRENADOR) y al final las tablas de apoyo del sistema.
   ===================================================================================== */

-- 2.1 SOCIO  (Aguirre Franco Jesús Antonio)
CREATE TABLE SOCIO (
    id_socio   INT IDENTITY(1,1) NOT NULL,
    nombre     VARCHAR(35) NOT NULL,
    direccion  VARCHAR(25) NULL,
    telefono   VARCHAR(12) NOT NULL,
    correo     VARCHAR(35) NOT NULL,
    fecha_reg  DATE        NOT NULL,
    estado     VARCHAR(15) NOT NULL
);
GO

-- 2.2 MEMBRESIAS  (Díaz Romero Diego Alonso)
CREATE TABLE MEMBRESIAS (
    id_membresia  INT IDENTITY(1,1) NOT NULL,
    nombre        VARCHAR(50)  NOT NULL,
    descripcion   VARCHAR(150) NULL,
    duracion_dias INT          NOT NULL,
    precio        DECIMAL(8,2) NOT NULL,
    estatus       VARCHAR(10)  NOT NULL
);
GO

-- 2.3 ENTRENADORES  (Aguilar Corrales Jesús Antonio)
CREATE TABLE ENTRENADORES (
    id_entrenador      INT IDENTITY(1,1) NOT NULL,
    nombre             VARCHAR(50)   NOT NULL,
    apellido_paterno   VARCHAR(50)   NOT NULL,
    apellido_materno   VARCHAR(50)   NULL,
    telefono           VARCHAR(15)   NOT NULL,
    correo             VARCHAR(100)  NOT NULL,
    especialidad       VARCHAR(50)   NOT NULL,
    horario            VARCHAR(30)   NOT NULL,
    sueldo             DECIMAL(10,2) NOT NULL,
    fecha_contratacion DATE          NOT NULL,
    estatus            VARCHAR(10)   NOT NULL
);
GO

-- 2.4 PAGOS  (Aguilar Corrales Jesús Antonio)
CREATE TABLE PAGOS (
    id_pago           INT IDENTITY(1,1) NOT NULL,
    id_socio          INT          NOT NULL,
    id_membresia      INT          NOT NULL,
    fecha_pago        DATE         NOT NULL,
    fecha_inicio      DATE         NOT NULL,
    fecha_vencimiento DATE         NOT NULL,
    monto             DECIMAL(8,2) NOT NULL,
    metodo_pago       VARCHAR(15)  NOT NULL,
    observaciones     VARCHAR(100) NULL
);
GO

-- 2.5 ASIGNACION_ENTRENADOR  (Aguilar Corrales Jesús Antonio)
CREATE TABLE ASIGNACION_ENTRENADOR (
    id_asignacion    INT IDENTITY(1,1) NOT NULL,
    id_socio         INT         NOT NULL,
    id_entrenador    INT         NOT NULL,
    fecha_asignacion DATE        NOT NULL,
    fecha_fin        DATE        NULL,
    horario          VARCHAR(30) NOT NULL,
    dias_semana      TINYINT     NOT NULL,
    estatus          VARCHAR(12) NOT NULL
);
GO

-- 2.6 USUARIOS del sistema (inicio de sesión de la aplicación)  (Aguilar Corrales Jesús Antonio)
CREATE TABLE USUARIOS (
    id_usuario  INT IDENTITY(1,1) NOT NULL,
    usuario     VARCHAR(30)    NOT NULL,
    contrasena  VARBINARY(32)  NOT NULL,      -- SHA2_256 de la contraseña
    nombre      VARCHAR(60)    NOT NULL,
    rol         VARCHAR(15)    NOT NULL,
    activo      BIT            NOT NULL
);
GO

-- 2.7 BITACORA_SOCIO (la llena el trigger tr_Socio_Bitacora)  (Aguirre Franco Jesús Antonio)
CREATE TABLE BITACORA_SOCIO (
    id_bitacora INT IDENTITY(1,1) NOT NULL,
    id_socio    INT          NOT NULL,
    accion      VARCHAR(10)  NOT NULL,
    detalle     VARCHAR(200) NULL,
    usuario     VARCHAR(100) NOT NULL,
    fecha       DATETIME     NOT NULL,
    terminal    VARCHAR(100) NOT NULL
);
GO

-- 2.8 HISTORIAL_PRECIOS (la llena el trigger tr_Membresia_HistorialPrecio)  (Díaz Romero Diego Alonso)
CREATE TABLE HISTORIAL_PRECIOS (
    id_historial    INT IDENTITY(1,1) NOT NULL,
    id_membresia    INT          NOT NULL,
    precio_anterior DECIMAL(8,2) NOT NULL,
    precio_nuevo    DECIMAL(8,2) NOT NULL,
    usuario         VARCHAR(100) NOT NULL,
    fecha           DATETIME     NOT NULL
);
GO


/* =====================================================================================
   3. REGLAS DE INTEGRIDAD
   PRIMARY KEY, FOREIGN KEY, UNIQUE, CHECK y DEFAULT con los nombres del diccionario de datos.
   ===================================================================================== */

-- 3.1 SOCIO  (Aguirre Franco Jesús Antonio)
ALTER TABLE SOCIO ADD
    CONSTRAINT PK_SOCIO_idsocio  PRIMARY KEY (id_socio),
    CONSTRAINT UQ_SOCIO_correo   UNIQUE (correo),
    CONSTRAINT CK_SOCIO_estado   CHECK (estado IN ('Vigente', 'Vencida', 'Cancelada')),
    CONSTRAINT DF_SOCIO_fechareg DEFAULT GETDATE() FOR fecha_reg,
    CONSTRAINT DF_SOCIO_estado   DEFAULT 'Vencida' FOR estado;
GO

-- 3.2 MEMBRESIAS  (Díaz Romero Diego Alonso)
ALTER TABLE MEMBRESIAS ADD
    CONSTRAINT PK_membresias        PRIMARY KEY (id_membresia),
    CONSTRAINT UQ_membresias_nombre UNIQUE (nombre),
    CONSTRAINT CHK_duracion_dias    CHECK (duracion_dias > 0),
    CONSTRAINT CHK_precio           CHECK (precio >= 0),
    CONSTRAINT CHK_estatus          CHECK (estatus IN ('Activo', 'Inactivo')),
    CONSTRAINT DF_estatus           DEFAULT 'Activo' FOR estatus;
GO

-- 3.3 ENTRENADORES  (Aguilar Corrales Jesús Antonio)
ALTER TABLE ENTRENADORES ADD
    CONSTRAINT PK_entrenadores          PRIMARY KEY (id_entrenador),
    CONSTRAINT UQ_telefono              UNIQUE (telefono),
    CONSTRAINT UQ_correo                UNIQUE (correo),
    CONSTRAINT CHK_sueldo               CHECK (sueldo > 0),
    CONSTRAINT CHK_entrenadores_estatus CHECK (estatus IN ('Activo', 'Inactivo')),
    CONSTRAINT DF_fecha_contratacion    DEFAULT GETDATE() FOR fecha_contratacion,
    CONSTRAINT DF_entrenadores_estatus  DEFAULT 'Activo' FOR estatus;
GO

-- 3.4 PAGOS  (Aguilar Corrales Jesús Antonio)
ALTER TABLE PAGOS ADD
    CONSTRAINT PK_pagos           PRIMARY KEY (id_pago),
    CONSTRAINT FK_pagos_socio     FOREIGN KEY (id_socio)     REFERENCES SOCIO (id_socio),
    CONSTRAINT FK_pagos_membresia FOREIGN KEY (id_membresia) REFERENCES MEMBRESIAS (id_membresia),
    CONSTRAINT CHK_pagos_fechas   CHECK (fecha_vencimiento > fecha_inicio),
    CONSTRAINT CHK_pagos_monto    CHECK (monto > 0),
    CONSTRAINT CHK_pagos_metodo   CHECK (metodo_pago IN ('Efectivo', 'Tarjeta', 'Transferencia')),
    CONSTRAINT DF_pagos_fecha_pago DEFAULT GETDATE() FOR fecha_pago,
    CONSTRAINT DF_pagos_metodo     DEFAULT 'Efectivo' FOR metodo_pago;
GO

-- 3.5 ASIGNACION_ENTRENADOR  (Aguilar Corrales Jesús Antonio)
ALTER TABLE ASIGNACION_ENTRENADOR ADD
    CONSTRAINT PK_asignacion            PRIMARY KEY (id_asignacion),
    CONSTRAINT FK_asignacion_socio      FOREIGN KEY (id_socio)      REFERENCES SOCIO (id_socio),
    CONSTRAINT FK_asignacion_entrenador FOREIGN KEY (id_entrenador) REFERENCES ENTRENADORES (id_entrenador),
    CONSTRAINT UQ_asignacion            UNIQUE (id_socio, id_entrenador, fecha_asignacion),
    CONSTRAINT CHK_asignacion_fechas    CHECK (fecha_fin IS NULL OR fecha_fin >= fecha_asignacion),
    CONSTRAINT CHK_asignacion_dias      CHECK (dias_semana BETWEEN 1 AND 7),
    CONSTRAINT CHK_asignacion_estatus   CHECK (estatus IN ('Activa', 'Finalizada')),
    CONSTRAINT DF_asignacion_fecha      DEFAULT GETDATE() FOR fecha_asignacion,
    CONSTRAINT DF_asignacion_estatus    DEFAULT 'Activa' FOR estatus;
GO

-- 3.6 Tablas de apoyo  (USUARIOS: Aguilar / BITACORA_SOCIO: Aguirre / HISTORIAL_PRECIOS: Díaz)
ALTER TABLE USUARIOS ADD
    CONSTRAINT PK_usuarios         PRIMARY KEY (id_usuario),
    CONSTRAINT UQ_usuarios_usuario UNIQUE (usuario),
    CONSTRAINT CHK_usuarios_rol    CHECK (rol IN ('Administrador', 'Recepcion')),
    CONSTRAINT DF_usuarios_activo  DEFAULT 1 FOR activo;
ALTER TABLE BITACORA_SOCIO ADD
    CONSTRAINT PK_bitacora_socio PRIMARY KEY (id_bitacora),
    CONSTRAINT DF_bitacora_fecha DEFAULT GETDATE() FOR fecha;
ALTER TABLE HISTORIAL_PRECIOS ADD
    CONSTRAINT PK_historial_precios PRIMARY KEY (id_historial),
    CONSTRAINT FK_historial_membresia FOREIGN KEY (id_membresia) REFERENCES MEMBRESIAS (id_membresia),
    CONSTRAINT DF_historial_fecha DEFAULT GETDATE() FOR fecha;
GO

-- 3.7 DATOS INICIALES (para probar el sistema; las fechas se calculan a partir del día de hoy)
DECLARE @hoy DATE = CAST(GETDATE() AS DATE);

INSERT INTO MEMBRESIAS (nombre, descripcion, duracion_dias, precio, estatus) VALUES
('Visita',             'Acceso por un día al área de pesas y cardio',            1,   60.00, 'Activo'),
('Mensual',            'Acceso ilimitado al gimnasio por 30 días',              30,  450.00, 'Activo'),
('Mensual Estudiante', 'Mensualidad con descuento presentando credencial',      30,  350.00, 'Activo'),
('Trimestral',         'Acceso ilimitado por 90 días',                          90, 1200.00, 'Activo'),
('Semestral',          'Acceso ilimitado por 180 días y una evaluación física', 180, 2200.00, 'Activo'),
('Anual',              'Acceso ilimitado por 365 días, 2 evaluaciones y playera',365, 4000.00, 'Activo'),
('Promoción Verano',   'Promoción de temporada (ya no se vende)',               60,  700.00, 'Inactivo');

INSERT INTO ENTRENADORES (nombre, apellido_paterno, apellido_materno, telefono, correo, especialidad, horario, sueldo, fecha_contratacion, estatus) VALUES
('Carlos',   'Méndez',   'Ruiz',     '6621001122', 'carlos.mendez@gimnasio.com',   'Musculación',     'Lun-Vie 06:00-14:00', 12000.00, DATEADD(MONTH,-30,@hoy), 'Activo'),
('Daniela',  'Ochoa',    'Félix',    '6621003344', 'daniela.ochoa@gimnasio.com',   'Crossfit',        'Lun-Vie 14:00-22:00', 11500.00, DATEADD(MONTH,-18,@hoy), 'Activo'),
('Ricardo',  'Valdez',   NULL,       '6621005566', 'ricardo.valdez@gimnasio.com',  'Funcional',       'Lun-Sab 07:00-13:00', 10800.00, DATEADD(MONTH,-12,@hoy), 'Activo'),
('Andrea',   'Salazar',  'Moreno',   '6621007788', 'andrea.salazar@gimnasio.com',  'Yoga',            'Mar-Sab 08:00-12:00',  9500.00, DATEADD(MONTH,-8,@hoy),  'Activo'),
('Héctor',   'Ibarra',   'Gámez',    '6621009900', 'hector.ibarra@gimnasio.com',   'Cardio',          'Lun-Vie 16:00-21:00',  9800.00, DATEADD(MONTH,-40,@hoy), 'Inactivo');

INSERT INTO SOCIO (nombre, direccion, telefono, correo, fecha_reg, estado) VALUES
('Luis Fernando Castro',  'Col. Centro 123',       '6622101010', 'luis.castro@mail.com',     DATEADD(DAY,-200,@hoy), 'Vigente'),
('María José Soto',       'Col. Pitic 45',         '6622202020', 'mariajose.soto@mail.com',  DATEADD(DAY,-150,@hoy), 'Vigente'),
('Jorge Armando Ruiz',    'Col. Modelo 789',       '6622303030', 'jorge.ruiz@mail.com',      DATEADD(DAY,-120,@hoy), 'Vencida'),
('Paola Fernanda Lugo',   'Col. San Benito 12',    '6622404040', 'paola.lugo@mail.com',      DATEADD(DAY,-90,@hoy),  'Vigente'),
('Ana Sofía Medina',      'Col. Villa Satélite 9', '6622505050', 'ana.medina@mail.com',      DATEADD(DAY,-60,@hoy),  'Vigente'),
('Roberto Carlos Peña',   'Col. Balderrama 33',    '6622606060', 'roberto.pena@mail.com',    DATEADD(DAY,-45,@hoy),  'Vencida'),
('Fernanda Elizabeth Gil','Col. Olivares 210',     '6622707070', 'fernanda.gil@mail.com',    DATEADD(DAY,-30,@hoy),  'Vigente'),
('Diego Alejandro Haro',  'Col. Jesús García 7',   '6622808080', 'diego.haro@mail.com',      DATEADD(DAY,-20,@hoy),  'Vigente'),
('Karla Patricia Leyva',  'Col. Las Quintas 55',   '6622909090', 'karla.leyva@mail.com',     DATEADD(DAY,-25,@hoy),  'Vigente'),
('Mario Alberto Torres',  'Col. El Sahuaro 18',    '6623010101', 'mario.torres@mail.com',    DATEADD(DAY,-300,@hoy), 'Cancelada');

INSERT INTO PAGOS (id_socio, id_membresia, fecha_pago, fecha_inicio, fecha_vencimiento, monto, metodo_pago, observaciones) VALUES
(1, 5, DATEADD(DAY,-200,@hoy), DATEADD(DAY,-200,@hoy), DATEADD(DAY,-20,@hoy),  2200.00, 'Tarjeta',       NULL),
(1, 4, DATEADD(DAY,-20,@hoy),  DATEADD(DAY,-20,@hoy),  DATEADD(DAY,70,@hoy),   1200.00, 'Tarjeta',       'Renovación'),
(2, 6, DATEADD(DAY,-150,@hoy), DATEADD(DAY,-150,@hoy), DATEADD(DAY,215,@hoy),  4000.00, 'Transferencia', NULL),
(3, 2, DATEADD(DAY,-120,@hoy), DATEADD(DAY,-120,@hoy), DATEADD(DAY,-90,@hoy),   450.00, 'Efectivo',      NULL),
(3, 2, DATEADD(DAY,-90,@hoy),  DATEADD(DAY,-90,@hoy),  DATEADD(DAY,-60,@hoy),   450.00, 'Efectivo',      'Renovación'),
(4, 4, DATEADD(DAY,-90,@hoy),  DATEADD(DAY,-90,@hoy),  DATEADD(DAY,0,@hoy),    1200.00, 'Efectivo',      NULL),
(4, 2, DATEADD(DAY,-2,@hoy),   DATEADD(DAY,0,@hoy),    DATEADD(DAY,30,@hoy),    450.00, 'Efectivo',      'Pago anticipado'),
(5, 3, DATEADD(DAY,-60,@hoy),  DATEADD(DAY,-60,@hoy),  DATEADD(DAY,-30,@hoy),   350.00, 'Efectivo',      'Credencial UNISON'),
(5, 3, DATEADD(DAY,-30,@hoy),  DATEADD(DAY,-30,@hoy),  DATEADD(DAY,0,@hoy),     350.00, 'Transferencia', 'Credencial UNISON'),
(5, 3, DATEADD(DAY,-1,@hoy),   DATEADD(DAY,0,@hoy),    DATEADD(DAY,30,@hoy),    350.00, 'Transferencia', 'Credencial UNISON'),
(6, 1, DATEADD(DAY,-45,@hoy),  DATEADD(DAY,-45,@hoy),  DATEADD(DAY,-44,@hoy),    60.00, 'Efectivo',      'Visita de prueba'),
(7, 2, DATEADD(DAY,-30,@hoy),  DATEADD(DAY,-30,@hoy),  DATEADD(DAY,0,@hoy),     450.00, 'Tarjeta',       NULL),
(7, 2, DATEADD(DAY,-1,@hoy),   DATEADD(DAY,0,@hoy),    DATEADD(DAY,30,@hoy),    450.00, 'Tarjeta',       'Renovación'),
(8, 4, DATEADD(DAY,-20,@hoy),  DATEADD(DAY,-20,@hoy),  DATEADD(DAY,70,@hoy),   1200.00, 'Efectivo',      NULL),
(9, 2, DATEADD(DAY,-25,@hoy),  DATEADD(DAY,-25,@hoy),  DATEADD(DAY,5,@hoy),     450.00, 'Transferencia', NULL),
(10,2, DATEADD(DAY,-300,@hoy), DATEADD(DAY,-300,@hoy), DATEADD(DAY,-270,@hoy),  450.00, 'Efectivo',      'Socio dio de baja su cuenta');

INSERT INTO ASIGNACION_ENTRENADOR (id_socio, id_entrenador, fecha_asignacion, fecha_fin, horario, dias_semana, estatus) VALUES
(1, 1, DATEADD(DAY,-190,@hoy), NULL,                   '06:00-07:00', 5, 'Activa'),
(2, 2, DATEADD(DAY,-140,@hoy), NULL,                   '19:00-20:00', 4, 'Activa'),
(2, 4, DATEADD(DAY,-100,@hoy), NULL,                   '09:00-10:00', 2, 'Activa'),
(3, 3, DATEADD(DAY,-115,@hoy), DATEADD(DAY,-60,@hoy),  '08:00-09:00', 3, 'Finalizada'),
(4, 1, DATEADD(DAY,-85,@hoy),  NULL,                   '07:00-08:00', 3, 'Activa'),
(7, 2, DATEADD(DAY,-25,@hoy),  NULL,                   '18:00-19:00', 5, 'Activa'),
(8, 3, DATEADD(DAY,-18,@hoy),  NULL,                   '10:00-11:00', 3, 'Activa');

-- Usuarios del sistema (contraseña guardada como hash SHA2_256)
INSERT INTO USUARIOS (usuario, contrasena, nombre, rol, activo) VALUES
('admin',     HASHBYTES('SHA2_256', N'admin123'), 'Administrador del gimnasio', 'Administrador', 1),
('recepcion', HASHBYTES('SHA2_256', N'recep123'), 'Recepción turno matutino',   'Recepcion',     1);
GO


/* =====================================================================================
   4. FUNCIONES
   ===================================================================================== */

-- 4.1 fn_FormatoNombre: primera letra de cada palabra en mayúscula  (Aguirre Franco Jesús Antonio)
CREATE FUNCTION dbo.fn_FormatoNombre (@texto VARCHAR(100))
RETURNS VARCHAR(100)
AS
BEGIN
    DECLARE @resultado VARCHAR(100) = '', @i INT = 1, @c CHAR(1), @anterior CHAR(1) = ' ';
    SET @texto = LOWER(LTRIM(RTRIM(@texto)));
    WHILE @i <= LEN(@texto)
    BEGIN
        SET @c = SUBSTRING(@texto, @i, 1);
        SET @resultado = @resultado + CASE WHEN @anterior = ' ' THEN UPPER(@c) ELSE @c END;
        SET @anterior = @c;
        SET @i = @i + 1;
    END
    RETURN @resultado;
END
GO

-- 4.2 fn_DiasRestantes: días que le quedan a la membresía de un socio (0 si ya venció)  (Aguirre Franco Jesús Antonio)
CREATE FUNCTION dbo.fn_DiasRestantes (@id_socio INT)
RETURNS INT
AS
BEGIN
    DECLARE @vence DATE = (SELECT MAX(fecha_vencimiento) FROM PAGOS WHERE id_socio = @id_socio);
    DECLARE @dias INT = DATEDIFF(DAY, CAST(GETDATE() AS DATE), @vence);
    RETURN CASE WHEN @dias IS NULL OR @dias < 0 THEN 0 ELSE @dias END;
END
GO

-- 4.3 fn_NombreCompletoEntrenador  (Aguilar Corrales Jesús Antonio)
CREATE FUNCTION dbo.fn_NombreCompletoEntrenador (@id_entrenador INT)
RETURNS VARCHAR(160)
AS
BEGIN
    RETURN (SELECT nombre + ' ' + apellido_paterno + ISNULL(' ' + apellido_materno, '')
            FROM ENTRENADORES WHERE id_entrenador = @id_entrenador);
END
GO

-- 4.4 fn_PrecioConDescuento: aplica un porcentaje de descuento a un precio  (Díaz Romero Diego Alonso)
CREATE FUNCTION dbo.fn_PrecioConDescuento (@precio DECIMAL(8,2), @porcentaje DECIMAL(5,2))
RETURNS DECIMAL(8,2)
AS
BEGIN
    RETURN ROUND(@precio - (@precio * @porcentaje / 100), 2);
END
GO

-- 4.5 fn_CostoPorDia: cuánto cuesta cada día de una membresía (precio / duración)  (Díaz Romero Diego Alonso)
CREATE FUNCTION dbo.fn_CostoPorDia (@precio DECIMAL(8,2), @duracion_dias INT)
RETURNS DECIMAL(8,2)
AS
BEGIN
    RETURN CASE WHEN @duracion_dias > 0 THEN ROUND(@precio / @duracion_dias, 2) ELSE 0 END;
END
GO

-- 4.6 fn_CalcularVencimiento: fecha de vencimiento según la duración de la membresía  (Aguilar Corrales Jesús Antonio)
CREATE FUNCTION dbo.fn_CalcularVencimiento (@id_membresia INT, @fecha_inicio DATE)
RETURNS DATE
AS
BEGIN
    RETURN (SELECT DATEADD(DAY, duracion_dias, @fecha_inicio) FROM MEMBRESIAS WHERE id_membresia = @id_membresia);
END
GO

-- 4.7 fn_TotalPagadoSocio: total que ha pagado un socio  (Aguilar Corrales Jesús Antonio)
CREATE FUNCTION dbo.fn_TotalPagadoSocio (@id_socio INT)
RETURNS DECIMAL(10,2)
AS
BEGIN
    RETURN ISNULL((SELECT SUM(monto) FROM PAGOS WHERE id_socio = @id_socio), 0);
END
GO


/* =====================================================================================
   5. TRANSACCIONES
   Además de estos ejemplos, los procedimientos sp_Pago_Registrar, sp_Pago_Eliminar,
   sp_Asignacion_Registrar y sp_Socio_Eliminar trabajan dentro de transacciones.
   ===================================================================================== */

-- 5.1 Renovación de membresía: registra el pago y actualiza el estado del socio; si algo falla
--     se deshace todo (COMMIT / ROLLBACK con TRY-CATCH)  (Aguilar Corrales Jesús Antonio)
BEGIN TRY
    BEGIN TRANSACTION;
        DECLARE @inicio DATE = CAST(GETDATE() AS DATE);
        INSERT INTO PAGOS (id_socio, id_membresia, fecha_inicio, fecha_vencimiento, monto, metodo_pago, observaciones)
        VALUES (6, 2, @inicio, dbo.fn_CalcularVencimiento(2, @inicio), 450.00, 'Efectivo', 'Renovación (transacción 5.1)');
        UPDATE SOCIO SET estado = 'Vigente' WHERE id_socio = 6;
    COMMIT TRANSACTION;
    PRINT 'Transacción 5.1: renovación registrada (COMMIT).';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'Transacción 5.1 cancelada (ROLLBACK): ' + ERROR_MESSAGE();
END CATCH
GO

-- 5.2 Ajuste de precios con SAVEPOINT: se aumenta 10% la mensualidad y la trimestral, y se
--     deshace solo el aumento de la anual regresando al punto de guardado  (Díaz Romero Diego Alonso)
BEGIN TRANSACTION;
    UPDATE MEMBRESIAS SET precio = precio * 1.10 WHERE nombre IN ('Mensual', 'Trimestral');
    SAVE TRANSACTION antes_anual;
    UPDATE MEMBRESIAS SET precio = precio * 1.10 WHERE nombre = 'Anual';
    ROLLBACK TRANSACTION antes_anual;      -- la anual conserva su precio
COMMIT TRANSACTION;
PRINT 'Transacción 5.2: aumento aplicado a Mensual y Trimestral; la Anual se deshizo con SAVEPOINT.';
GO

-- 5.3 Alta de socio con su primer pago: si el pago no es válido (monto 0) se deshace también el
--     alta del socio (ROLLBACK)  (Aguirre Franco Jesús Antonio)
BEGIN TRY
    BEGIN TRANSACTION;
        INSERT INTO SOCIO (nombre, direccion, telefono, correo, estado)
        VALUES ('Socio De Prueba', 'Col. Centro 1', '6620000000', 'prueba.transaccion@mail.com', 'Vigente');
        DECLARE @nuevo INT = SCOPE_IDENTITY();
        INSERT INTO PAGOS (id_socio, id_membresia, fecha_inicio, fecha_vencimiento, monto)
        VALUES (@nuevo, 2, CAST(GETDATE() AS DATE), DATEADD(DAY, 30, CAST(GETDATE() AS DATE)), 0);  -- viola CHK_pagos_monto
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'Transacción 5.3 cancelada (ROLLBACK), el socio no se registró: ' + ERROR_MESSAGE();
END CATCH
GO


/* =====================================================================================
   6. VISTAS
   ===================================================================================== */

-- 6.1 vw_Socios: socios con su último vencimiento, días restantes y total pagado  (Aguirre Franco Jesús Antonio)
CREATE VIEW vw_Socios
AS
SELECT S.id_socio, S.nombre, S.direccion, S.telefono, S.correo, S.fecha_reg, S.estado,
       (SELECT MAX(P.fecha_vencimiento) FROM PAGOS AS P WHERE P.id_socio = S.id_socio) AS ultimo_vencimiento,
       dbo.fn_DiasRestantes(S.id_socio)  AS dias_restantes,
       dbo.fn_TotalPagadoSocio(S.id_socio) AS total_pagado
FROM SOCIO AS S;
GO

-- 6.2 vw_Membresias_Activas: membresías que se pueden contratar  (Díaz Romero Diego Alonso)
CREATE VIEW vw_Membresias_Activas
AS
SELECT id_membresia, nombre, descripcion, duracion_dias, precio,
       dbo.fn_PrecioConDescuento(precio, 10) AS precio_promocion_10,
       dbo.fn_CostoPorDia(precio, duracion_dias) AS costo_por_dia
FROM MEMBRESIAS
WHERE estatus = 'Activo';
GO

-- 6.3 vw_Entrenadores: entrenadores con nombre completo y número de socios activos  (Aguilar Corrales Jesús Antonio)
CREATE VIEW vw_Entrenadores
AS
SELECT E.id_entrenador, dbo.fn_NombreCompletoEntrenador(E.id_entrenador) AS nombre_completo,
       E.nombre, E.apellido_paterno, E.apellido_materno, E.telefono, E.correo, E.especialidad,
       E.horario, E.sueldo, E.fecha_contratacion, E.estatus,
       (SELECT COUNT(*) FROM ASIGNACION_ENTRENADOR AS A
        WHERE A.id_entrenador = E.id_entrenador AND A.estatus = 'Activa') AS socios_activos
FROM ENTRENADORES AS E;
GO

-- 6.4 vw_Pagos_Detalle: pagos con nombre del socio y de la membresía  (Aguilar Corrales Jesús Antonio)
CREATE VIEW vw_Pagos_Detalle
AS
SELECT P.id_pago, P.id_socio, S.nombre AS socio, P.id_membresia, M.nombre AS membresia,
       P.fecha_pago, P.fecha_inicio, P.fecha_vencimiento, P.monto, P.metodo_pago, P.observaciones
FROM PAGOS AS P
INNER JOIN SOCIO      AS S ON P.id_socio = S.id_socio
INNER JOIN MEMBRESIAS AS M ON P.id_membresia = M.id_membresia;
GO

-- 6.5 vw_Asignaciones_Detalle: asignaciones con nombre del socio y del entrenador  (Aguilar Corrales Jesús Antonio)
CREATE VIEW vw_Asignaciones_Detalle
AS
SELECT A.id_asignacion, A.id_socio, S.nombre AS socio, A.id_entrenador,
       dbo.fn_NombreCompletoEntrenador(A.id_entrenador) AS entrenador, E.especialidad,
       A.fecha_asignacion, A.fecha_fin, A.horario, A.dias_semana, A.estatus
FROM ASIGNACION_ENTRENADOR AS A
INNER JOIN SOCIO        AS S ON A.id_socio = S.id_socio
INNER JOIN ENTRENADORES AS E ON A.id_entrenador = E.id_entrenador;
GO

-- 6.6 vw_Ingresos_Mensuales: total cobrado por mes  (Aguilar Corrales Jesús Antonio)
CREATE VIEW vw_Ingresos_Mensuales
AS
SELECT YEAR(fecha_pago) AS anio, MONTH(fecha_pago) AS mes,
       COUNT(*) AS numero_pagos, SUM(monto) AS total
FROM PAGOS
GROUP BY YEAR(fecha_pago), MONTH(fecha_pago);
GO


/* =====================================================================================
   7. PROCEDIMIENTOS ALMACENADOS  (los usa la aplicación en C#)
   ===================================================================================== */

/* ---------- 7.1 SOCIO  (Aguirre Franco Jesús Antonio) ---------- */
CREATE PROCEDURE sp_Socio_Insertar
    @nombre VARCHAR(35), @direccion VARCHAR(25), @telefono VARCHAR(12), @correo VARCHAR(35)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM SOCIO WHERE correo = @correo)
        THROW 50001, 'Ya existe un socio registrado con ese correo.', 1;
    INSERT INTO SOCIO (nombre, direccion, telefono, correo, estado)
    VALUES (dbo.fn_FormatoNombre(@nombre), @direccion, @telefono, LOWER(@correo), 'Vencida');
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS id_socio;
END
GO

CREATE PROCEDURE sp_Socio_Actualizar
    @id_socio INT, @nombre VARCHAR(35), @direccion VARCHAR(25), @telefono VARCHAR(12),
    @correo VARCHAR(35), @estado VARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM SOCIO WHERE id_socio = @id_socio)
        THROW 50002, 'El socio no existe.', 1;
    IF EXISTS (SELECT 1 FROM SOCIO WHERE correo = @correo AND id_socio <> @id_socio)
        THROW 50001, 'Ya existe otro socio registrado con ese correo.', 1;
    UPDATE SOCIO
    SET nombre = dbo.fn_FormatoNombre(@nombre), direccion = @direccion, telefono = @telefono,
        correo = LOWER(@correo), estado = @estado
    WHERE id_socio = @id_socio;
END
GO

CREATE PROCEDURE sp_Socio_Eliminar
    @id_socio INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM SOCIO WHERE id_socio = @id_socio)
        THROW 50002, 'El socio no existe.', 1;
    IF EXISTS (SELECT 1 FROM PAGOS WHERE id_socio = @id_socio)
    BEGIN
        -- Si tiene pagos no se borra (se conserva el historial): se cancela y se finalizan sus asignaciones
        BEGIN TRANSACTION;
            UPDATE ASIGNACION_ENTRENADOR SET estatus = 'Finalizada', fecha_fin = CAST(GETDATE() AS DATE)
            WHERE id_socio = @id_socio AND estatus = 'Activa';
            UPDATE SOCIO SET estado = 'Cancelada' WHERE id_socio = @id_socio;
        COMMIT TRANSACTION;
        SELECT 'CANCELADO' AS resultado;
    END
    ELSE
    BEGIN
        BEGIN TRANSACTION;
            DELETE FROM ASIGNACION_ENTRENADOR WHERE id_socio = @id_socio;
            DELETE FROM SOCIO WHERE id_socio = @id_socio;
        COMMIT TRANSACTION;
        SELECT 'ELIMINADO' AS resultado;
    END
END
GO

CREATE PROCEDURE sp_Socio_Consultar
    @buscar VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Socios
    WHERE @buscar IS NULL OR @buscar = ''
       OR nombre LIKE '%' + @buscar + '%' OR correo LIKE '%' + @buscar + '%'
       OR telefono LIKE '%' + @buscar + '%' OR CAST(id_socio AS VARCHAR) = @buscar
    ORDER BY nombre;
END
GO

CREATE PROCEDURE sp_Socios_ActualizarEstados
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE S
    SET estado = CASE WHEN EXISTS (SELECT 1 FROM PAGOS AS P
                                   WHERE P.id_socio = S.id_socio
                                     AND P.fecha_vencimiento >= CAST(GETDATE() AS DATE)
                                     AND P.fecha_inicio <= CAST(GETDATE() AS DATE))
                      THEN 'Vigente' ELSE 'Vencida' END
    FROM SOCIO AS S
    WHERE S.estado <> 'Cancelada'
      AND S.estado <> CASE WHEN EXISTS (SELECT 1 FROM PAGOS AS P
                                        WHERE P.id_socio = S.id_socio
                                          AND P.fecha_vencimiento >= CAST(GETDATE() AS DATE)
                                          AND P.fecha_inicio <= CAST(GETDATE() AS DATE))
                           THEN 'Vigente' ELSE 'Vencida' END;   -- solo los que cambian
END
GO

/* ---------- 7.2 MEMBRESIAS  (Díaz Romero Diego Alonso) ---------- */
CREATE PROCEDURE sp_Membresia_Insertar
    @nombre VARCHAR(50), @descripcion VARCHAR(150), @duracion_dias INT, @precio DECIMAL(8,2)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM MEMBRESIAS WHERE nombre = @nombre)
        THROW 50011, 'Ya existe una membresía con ese nombre.', 1;
    INSERT INTO MEMBRESIAS (nombre, descripcion, duracion_dias, precio)
    VALUES (@nombre, @descripcion, @duracion_dias, @precio);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS id_membresia;
END
GO

CREATE PROCEDURE sp_Membresia_Actualizar
    @id_membresia INT, @nombre VARCHAR(50), @descripcion VARCHAR(150), @duracion_dias INT,
    @precio DECIMAL(8,2), @estatus VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM MEMBRESIAS WHERE nombre = @nombre AND id_membresia <> @id_membresia)
        THROW 50011, 'Ya existe otra membresía con ese nombre.', 1;
    UPDATE MEMBRESIAS
    SET nombre = @nombre, descripcion = @descripcion, duracion_dias = @duracion_dias,
        precio = @precio, estatus = @estatus
    WHERE id_membresia = @id_membresia;
END
GO

CREATE PROCEDURE sp_Membresia_Eliminar
    @id_membresia INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM PAGOS WHERE id_membresia = @id_membresia)
    BEGIN
        -- Ya tiene pagos: se desactiva en lugar de borrarse
        UPDATE MEMBRESIAS SET estatus = 'Inactivo' WHERE id_membresia = @id_membresia;
        SELECT 'DESACTIVADA' AS resultado;
    END
    ELSE
    BEGIN
        DELETE FROM HISTORIAL_PRECIOS WHERE id_membresia = @id_membresia;
        DELETE FROM MEMBRESIAS WHERE id_membresia = @id_membresia;
        SELECT 'ELIMINADA' AS resultado;
    END
END
GO

CREATE PROCEDURE sp_Membresia_Consultar
    @solo_activas BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_membresia, nombre, descripcion, duracion_dias, precio,
           dbo.fn_CostoPorDia(precio, duracion_dias) AS costo_por_dia, estatus
    FROM MEMBRESIAS
    WHERE @solo_activas = 0 OR estatus = 'Activo'
    ORDER BY duracion_dias, precio;
END
GO

/* ---------- 7.3 ENTRENADORES  (Aguilar Corrales Jesús Antonio) ---------- */
CREATE PROCEDURE sp_Entrenador_Insertar
    @nombre VARCHAR(50), @apellido_paterno VARCHAR(50), @apellido_materno VARCHAR(50),
    @telefono VARCHAR(15), @correo VARCHAR(100), @especialidad VARCHAR(50),
    @horario VARCHAR(30), @sueldo DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM ENTRENADORES WHERE telefono = @telefono OR correo = @correo)
        THROW 50021, 'Ya existe un entrenador con ese teléfono o correo.', 1;
    INSERT INTO ENTRENADORES (nombre, apellido_paterno, apellido_materno, telefono, correo, especialidad, horario, sueldo)
    VALUES (@nombre, @apellido_paterno, NULLIF(@apellido_materno, ''), @telefono, LOWER(@correo), @especialidad, @horario, @sueldo);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS id_entrenador;
END
GO

CREATE PROCEDURE sp_Entrenador_Actualizar
    @id_entrenador INT, @nombre VARCHAR(50), @apellido_paterno VARCHAR(50), @apellido_materno VARCHAR(50),
    @telefono VARCHAR(15), @correo VARCHAR(100), @especialidad VARCHAR(50), @horario VARCHAR(30),
    @sueldo DECIMAL(10,2), @estatus VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM ENTRENADORES
               WHERE (telefono = @telefono OR correo = @correo) AND id_entrenador <> @id_entrenador)
        THROW 50021, 'Ya existe otro entrenador con ese teléfono o correo.', 1;
    UPDATE ENTRENADORES
    SET nombre = @nombre, apellido_paterno = @apellido_paterno, apellido_materno = NULLIF(@apellido_materno, ''),
        telefono = @telefono, correo = LOWER(@correo), especialidad = @especialidad,
        horario = @horario, sueldo = @sueldo, estatus = @estatus
    WHERE id_entrenador = @id_entrenador;
END
GO

CREATE PROCEDURE sp_Entrenador_Eliminar
    @id_entrenador INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM ASIGNACION_ENTRENADOR WHERE id_entrenador = @id_entrenador)
    BEGIN
        -- Tiene historial de asignaciones: se da de baja (el trigger valida que no tenga socios activos)
        UPDATE ENTRENADORES SET estatus = 'Inactivo' WHERE id_entrenador = @id_entrenador;
        SELECT 'DESACTIVADO' AS resultado;
    END
    ELSE
    BEGIN
        DELETE FROM ENTRENADORES WHERE id_entrenador = @id_entrenador;
        SELECT 'ELIMINADO' AS resultado;
    END
END
GO

CREATE PROCEDURE sp_Entrenador_Consultar
    @buscar VARCHAR(50) = NULL, @solo_activos BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Entrenadores
    WHERE (@solo_activos = 0 OR estatus = 'Activo')
      AND (@buscar IS NULL OR @buscar = '' OR nombre_completo LIKE '%' + @buscar + '%'
           OR especialidad LIKE '%' + @buscar + '%')
    ORDER BY nombre_completo;
END
GO

/* ---------- 7.4 PAGOS  (Aguilar Corrales Jesús Antonio) ---------- */
CREATE PROCEDURE sp_Pago_Registrar
    @id_socio INT, @id_membresia INT, @metodo_pago VARCHAR(15) = 'Efectivo',
    @observaciones VARCHAR(100) = NULL, @fecha_inicio DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @estado VARCHAR(15), @precio DECIMAL(8,2), @estatus VARCHAR(10), @vence DATE;

    SELECT @estado = estado FROM SOCIO WHERE id_socio = @id_socio;
    IF @estado IS NULL          THROW 50031, 'El socio no existe.', 1;
    IF @estado = 'Cancelada'    THROW 50032, 'El socio está cancelado, no se le pueden registrar pagos.', 1;

    SELECT @precio = precio, @estatus = estatus FROM MEMBRESIAS WHERE id_membresia = @id_membresia;
    IF @precio IS NULL          THROW 50033, 'La membresía no existe.', 1;
    IF @estatus <> 'Activo'     THROW 50034, 'La membresía está inactiva, no se puede vender.', 1;

    -- Si no se indica fecha de inicio: si el socio aún tiene membresía vigente, la nueva empieza
    -- cuando termine la actual (renovación anticipada); si no, empieza hoy.
    IF @fecha_inicio IS NULL
    BEGIN
        SELECT @fecha_inicio = MAX(fecha_vencimiento) FROM PAGOS WHERE id_socio = @id_socio;
        IF @fecha_inicio IS NULL OR @fecha_inicio < CAST(GETDATE() AS DATE)
            SET @fecha_inicio = CAST(GETDATE() AS DATE);
    END
    SET @vence = dbo.fn_CalcularVencimiento(@id_membresia, @fecha_inicio);

    BEGIN TRY
        BEGIN TRANSACTION;
            INSERT INTO PAGOS (id_socio, id_membresia, fecha_inicio, fecha_vencimiento, monto, metodo_pago, observaciones)
            VALUES (@id_socio, @id_membresia, @fecha_inicio, @vence, @precio, @metodo_pago, NULLIF(@observaciones, ''));
            DECLARE @id_pago INT = SCOPE_IDENTITY();
            -- El trigger tr_Pago_ActualizarEstadoSocio actualiza el estado del socio
        COMMIT TRANSACTION;
        SELECT @id_pago AS id_pago, @fecha_inicio AS fecha_inicio, @vence AS fecha_vencimiento, @precio AS monto;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE sp_Pago_Eliminar
    @id_pago INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM PAGOS WHERE id_pago = @id_pago)
        THROW 50035, 'El pago no existe.', 1;
    BEGIN TRY
        BEGIN TRANSACTION;
            DELETE FROM PAGOS WHERE id_pago = @id_pago;   -- el trigger recalcula el estado del socio
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE sp_Pagos_Consultar
    @id_socio INT = NULL, @desde DATE = NULL, @hasta DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Pagos_Detalle
    WHERE (@id_socio IS NULL OR id_socio = @id_socio)
      AND (@desde IS NULL OR fecha_pago >= @desde)
      AND (@hasta IS NULL OR fecha_pago <= @hasta)
    ORDER BY fecha_pago DESC, id_pago DESC;
END
GO

CREATE PROCEDURE sp_Reporte_Ingresos
    @desde DATE, @hasta DATE
AS
BEGIN
    SET NOCOUNT ON;
    -- Resumen por membresía
    SELECT membresia, COUNT(*) AS pagos, SUM(monto) AS total
    FROM vw_Pagos_Detalle
    WHERE fecha_pago BETWEEN @desde AND @hasta
    GROUP BY membresia
    ORDER BY total DESC;
    -- Resumen por método de pago
    SELECT metodo_pago, COUNT(*) AS pagos, SUM(monto) AS total
    FROM PAGOS
    WHERE fecha_pago BETWEEN @desde AND @hasta
    GROUP BY metodo_pago
    ORDER BY total DESC;
END
GO

/* ---------- 7.5 ASIGNACION_ENTRENADOR  (Aguilar Corrales Jesús Antonio) ---------- */
CREATE PROCEDURE sp_Asignacion_Registrar
    @id_socio INT, @id_entrenador INT, @horario VARCHAR(30), @dias_semana TINYINT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM ASIGNACION_ENTRENADOR
               WHERE id_socio = @id_socio AND id_entrenador = @id_entrenador AND estatus = 'Activa')
        THROW 50041, 'El socio ya tiene una asignación activa con ese entrenador.', 1;
    BEGIN TRY
        BEGIN TRANSACTION;
            -- El trigger tr_Asignacion_Validar revisa que el socio esté vigente y el entrenador activo
            INSERT INTO ASIGNACION_ENTRENADOR (id_socio, id_entrenador, horario, dias_semana)
            VALUES (@id_socio, @id_entrenador, @horario, @dias_semana);
            DECLARE @id INT = SCOPE_IDENTITY();
        COMMIT TRANSACTION;
        SELECT @id AS id_asignacion;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE sp_Asignacion_Finalizar
    @id_asignacion INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE ASIGNACION_ENTRENADOR
    SET estatus = 'Finalizada', fecha_fin = CAST(GETDATE() AS DATE)
    WHERE id_asignacion = @id_asignacion AND estatus = 'Activa';
    IF @@ROWCOUNT = 0
        THROW 50042, 'La asignación no existe o ya estaba finalizada.', 1;
END
GO

CREATE PROCEDURE sp_Asignaciones_Consultar
    @id_socio INT = NULL, @id_entrenador INT = NULL, @solo_activas BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Asignaciones_Detalle
    WHERE (@id_socio IS NULL OR id_socio = @id_socio)
      AND (@id_entrenador IS NULL OR id_entrenador = @id_entrenador)
      AND (@solo_activas = 0 OR estatus = 'Activa')
    ORDER BY estatus, fecha_asignacion DESC;
END
GO

/* ---------- 7.6 USUARIOS  (Aguilar Corrales Jesús Antonio) ---------- */
CREATE PROCEDURE sp_Usuario_Login
    @usuario VARCHAR(30), @contrasena NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_usuario, usuario, nombre, rol
    FROM USUARIOS
    WHERE usuario = @usuario AND contrasena = HASHBYTES('SHA2_256', @contrasena) AND activo = 1;
END
GO


/* =====================================================================================
   8. TRIGGERS
   ===================================================================================== */

-- 8.1 tr_Socio_Bitacora: registra en BITACORA_SOCIO cada alta, cambio o baja de socios con el
--     usuario, la fecha y la terminal  (Aguirre Franco Jesús Antonio)
CREATE TRIGGER tr_Socio_Bitacora
ON SOCIO
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO BITACORA_SOCIO (id_socio, accion, detalle, usuario, fecha, terminal)
    SELECT I.id_socio,
           CASE WHEN D.id_socio IS NULL THEN 'INSERT' ELSE 'UPDATE' END,
           CASE WHEN D.id_socio IS NULL THEN 'Alta de ' + I.nombre
                WHEN D.estado <> I.estado THEN 'Estado: ' + D.estado + ' -> ' + I.estado
                ELSE 'Datos actualizados de ' + I.nombre END,
           SUSER_SNAME(), GETDATE(), HOST_NAME()
    FROM inserted AS I
    LEFT JOIN deleted AS D ON I.id_socio = D.id_socio
    WHERE D.id_socio IS NULL                                  -- alta
       OR D.nombre <> I.nombre OR ISNULL(D.direccion, '') <> ISNULL(I.direccion, '')
       OR D.telefono <> I.telefono OR D.correo <> I.correo OR D.estado <> I.estado;  -- cambio real

    INSERT INTO BITACORA_SOCIO (id_socio, accion, detalle, usuario, fecha, terminal)
    SELECT D.id_socio, 'DELETE', 'Baja de ' + D.nombre, SUSER_SNAME(), GETDATE(), HOST_NAME()
    FROM deleted AS D
    WHERE NOT EXISTS (SELECT 1 FROM inserted AS I WHERE I.id_socio = D.id_socio);
END
GO

-- 8.2 tr_Membresia_HistorialPrecio: guarda el historial cuando cambia el precio de una
--     membresía  (Díaz Romero Diego Alonso)
CREATE TRIGGER tr_Membresia_HistorialPrecio
ON MEMBRESIAS
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(precio)
        INSERT INTO HISTORIAL_PRECIOS (id_membresia, precio_anterior, precio_nuevo, usuario, fecha)
        SELECT I.id_membresia, D.precio, I.precio, SUSER_SNAME(), GETDATE()
        FROM inserted AS I
        INNER JOIN deleted AS D ON I.id_membresia = D.id_membresia
        WHERE I.precio <> D.precio;
END
GO

-- 8.3 tr_Entrenador_EvitarBaja: no permite dar de baja a un entrenador que todavía tiene socios
--     con asignación activa  (Aguilar Corrales Jesús Antonio)
CREATE TRIGGER tr_Entrenador_EvitarBaja
ON ENTRENADORES
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted AS I
               INNER JOIN deleted AS D ON I.id_entrenador = D.id_entrenador
               WHERE I.estatus = 'Inactivo' AND D.estatus = 'Activo'
                 AND EXISTS (SELECT 1 FROM ASIGNACION_ENTRENADOR AS A
                             WHERE A.id_entrenador = I.id_entrenador AND A.estatus = 'Activa'))
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50051, 'No se puede dar de baja al entrenador: todavía tiene socios con asignación activa.', 1;
    END
END
GO

-- 8.4 tr_Pago_ActualizarEstadoSocio: al registrar o eliminar un pago recalcula si el socio
--     queda Vigente o Vencida (los socios cancelados no cambian)  (Aguilar Corrales Jesús Antonio)
CREATE TRIGGER tr_Pago_ActualizarEstadoSocio
ON PAGOS
AFTER INSERT, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE S
    SET estado = CASE WHEN EXISTS (SELECT 1 FROM PAGOS AS P
                                   WHERE P.id_socio = S.id_socio
                                     AND P.fecha_vencimiento >= CAST(GETDATE() AS DATE)
                                     AND P.fecha_inicio <= CAST(GETDATE() AS DATE))
                      THEN 'Vigente' ELSE 'Vencida' END
    FROM SOCIO AS S
    WHERE S.estado <> 'Cancelada'
      AND S.id_socio IN (SELECT id_socio FROM inserted UNION SELECT id_socio FROM deleted);
END
GO

-- 8.5 tr_Asignacion_Validar: solo se puede asignar entrenador a socios vigentes y con
--     entrenadores activos  (Aguilar Corrales Jesús Antonio)
CREATE TRIGGER tr_Asignacion_Validar
ON ASIGNACION_ENTRENADOR
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted AS I INNER JOIN SOCIO AS S ON I.id_socio = S.id_socio
               WHERE S.estado <> 'Vigente')
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50061, 'Solo se puede asignar entrenador a socios con membresía vigente.', 1;
    END
    IF EXISTS (SELECT 1 FROM inserted AS I INNER JOIN ENTRENADORES AS E ON I.id_entrenador = E.id_entrenador
               WHERE E.estatus <> 'Activo')
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50062, 'El entrenador seleccionado está inactivo.', 1;
    END
END
GO

-- 8.6 tr_Membresia_EvitarBorrado (INSTEAD OF DELETE): en lugar de borrar una membresía que ya
--     tiene pagos la pasa a 'Inactivo'; las que no tienen pagos sí se borran (con su historial)
--     (Díaz Romero Diego Alonso)
CREATE TRIGGER tr_Membresia_EvitarBorrado
ON MEMBRESIAS
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE M SET estatus = 'Inactivo'
    FROM MEMBRESIAS AS M
    INNER JOIN deleted AS D ON M.id_membresia = D.id_membresia
    WHERE EXISTS (SELECT 1 FROM PAGOS AS P WHERE P.id_membresia = D.id_membresia);

    DELETE H FROM HISTORIAL_PRECIOS AS H
    INNER JOIN deleted AS D ON H.id_membresia = D.id_membresia
    WHERE NOT EXISTS (SELECT 1 FROM PAGOS AS P WHERE P.id_membresia = D.id_membresia);

    DELETE M FROM MEMBRESIAS AS M
    INNER JOIN deleted AS D ON M.id_membresia = D.id_membresia
    WHERE NOT EXISTS (SELECT 1 FROM PAGOS AS P WHERE P.id_membresia = D.id_membresia);
END
GO

-- 8.7 tr_Entrenador_EvitarBorrado (INSTEAD OF DELETE): en lugar de borrar a un entrenador que ya
--     tiene asignaciones lo pasa a 'Inactivo' (y entonces tr_Entrenador_EvitarBaja revisa que no
--     tenga socios activos); los que no tienen asignaciones sí se borran
--     (Aguilar Corrales Jesús Antonio)
CREATE TRIGGER tr_Entrenador_EvitarBorrado
ON ENTRENADORES
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE E SET estatus = 'Inactivo'
    FROM ENTRENADORES AS E
    INNER JOIN deleted AS D ON E.id_entrenador = D.id_entrenador
    WHERE EXISTS (SELECT 1 FROM ASIGNACION_ENTRENADOR AS A WHERE A.id_entrenador = D.id_entrenador);

    DELETE E FROM ENTRENADORES AS E
    INNER JOIN deleted AS D ON E.id_entrenador = D.id_entrenador
    WHERE NOT EXISTS (SELECT 1 FROM ASIGNACION_ENTRENADOR AS A WHERE A.id_entrenador = D.id_entrenador);
END
GO

-- Al terminar se actualizan los estados de los socios según la fecha de hoy
EXEC sp_Socios_ActualizarEstados;
GO
PRINT 'GimnasioDB creada correctamente.';
GO
