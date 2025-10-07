CREATE DATABASE PROYECTO_CRUD40EdgarBLANCO;
GO

USE PROYECTO_CRUD40EdgarBLANCO;
GO
-- Roles, permisos y usuarios
CREATE TABLE rol (
    id_Rol INT PRIMARY KEY IDENTITY(1,1),
    nombre_Rol NVARCHAR(50) NOT NULL UNIQUE,
    descripcion NVARCHAR(100)
);
GO

CREATE TABLE permiso (
    id_Permiso INT PRIMARY KEY IDENTITY(1,1),
    nombre_Permiso NVARCHAR(50) NOT NULL UNIQUE,
    descripcion NVARCHAR(100)
);
GO

CREATE TABLE rol_Permiso (
    id_Rol INT NOT NULL,
    id_Permiso INT NOT NULL,
    PRIMARY KEY (id_Rol, id_Permiso),
    FOREIGN KEY (id_Rol) REFERENCES rol(id_Rol),
    FOREIGN KEY (id_Permiso) REFERENCES permiso(id_Permiso)
);
GO

CREATE TABLE usuario (
    id_Usuario INT PRIMARY KEY IDENTITY(1,1),
    nombre_Usuario NVARCHAR(50) NOT NULL,
    clave NVARCHAR(255) NOT NULL,
    correo NVARCHAR(100) NOT NULL UNIQUE,
    id_Rol INT NOT NULL,
    FOREIGN KEY (id_Rol) REFERENCES rol(id_Rol)
);
GO

CREATE TABLE log_Actividad (
    id_Log INT PRIMARY KEY IDENTITY(1,1),
    id_Usuario INT,
    accion NVARCHAR(100),
    fecha DATETIME,
    FOREIGN KEY (id_Usuario) REFERENCES usuario(id_Usuario)
);
GO

-- Proveedores, productos e inventario
CREATE TABLE proveedor (
    id_Proveedor INT PRIMARY KEY IDENTITY(1,1),
    nombre_Proveedor NVARCHAR(100) NOT NULL UNIQUE,
    telefono NVARCHAR(50),
    correo NVARCHAR(100),
    direccion NVARCHAR(150)
);
GO

CREATE TABLE producto (
    id_Producto INT PRIMARY KEY IDENTITY(1,1),
    nombre NVARCHAR(100) NOT NULL UNIQUE,
    descripcion NVARCHAR(200),
    precio DECIMAL(10,2) NOT NULL CHECK (precio > 0),
    unidad NVARCHAR(20) NOT NULL,
    estado BIT,
    id_Proveedor INT NOT NULL,
    FOREIGN KEY (id_Proveedor) REFERENCES proveedor(id_Proveedor)
);
GO

CREATE TABLE movimiento_Inventario (
    id_Movimiento INT PRIMARY KEY IDENTITY(1,1),
    id_Producto INT NOT NULL,
    cantidad INT NOT NULL CHECK (cantidad > 0),
    tipo_Movimiento NVARCHAR(20) NOT NULL CHECK (tipo_Movimiento IN ('Entrada', 'Salida')),
    fecha_Registro DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (id_Producto) REFERENCES producto(id_Producto)
);
GO

-- Ventas
CREATE TABLE venta (
    id_Venta INT PRIMARY KEY IDENTITY(1,1),
    fecha DATETIME DEFAULT GETDATE(),
    id_Usuario INT NOT NULL,
    total DECIMAL(10,2) NOT NULL CHECK (total >= 0),
    FOREIGN KEY (id_Usuario) REFERENCES usuario(id_Usuario)
);
GO

CREATE TABLE detalle_Venta (
    id_DetalleVenta INT PRIMARY KEY IDENTITY(1,1),
    id_Venta INT NOT NULL,
    id_Producto INT NOT NULL,
    cantidad INT NOT NULL CHECK (cantidad > 0),
    precio_Unitario DECIMAL(10,2) NOT NULL CHECK (precio_Unitario > 0),
    FOREIGN KEY (id_Venta) REFERENCES venta(id_Venta),
    FOREIGN KEY (id_Producto) REFERENCES producto(id_Producto)
);
SELECT TOP 1 nombre FROM producto;

GO
-- Inserción de roles
INSERT INTO rol (nombre_Rol, descripcion) VALUES
('Administrador', 'Rol con acceso total al sistema, incluyendo gestión de usuarios, inventario y ventas'),
('Vendedor', 'Rol encargado de registrar y consultar ventas realizadas a clientes'),
('Almacenista', 'Rol responsable de controlar stock, y proveedores');
GO
INSERT INTO proveedor (nombre_Proveedor, telefono, correo, direccion) VALUES ('Proveedora El Sol', '7890-1234', 'elsol@correo.com', 'Calle Luna #12');
INSERT INTO proveedor (nombre_Proveedor, telefono, correo, direccion) VALUES ('Distribuidora Rápida', '7654-3210', 'rapida@correo.com', 'Av. Central, local 3');
INSERT INTO proveedor (nombre_Proveedor, telefono, correo, direccion) VALUES ('Comercial San Jorge', '7000-1111', 'sanjorge@correo.com', 'Pasaje 5, San Salvador');
INSERT INTO proveedor (nombre_Proveedor, telefono, correo, direccion) VALUES ('Almacén La Esquina', '7123-4567', 'esquina@correo.com', 'Esquina norte, Mejicanos');
INSERT INTO proveedor (nombre_Proveedor, telefono, correo, direccion) VALUES ('Proveedora Genérica', '7001-0001', 'generica@correo.com', 'Zona industrial, bodega 2');
INSERT INTO proveedor (nombre_Proveedor, telefono, correo, direccion) VALUES ('Todo Repuestos', '7456-7890', 'repuestos@correo.com', 'Calle antigua a Zacamil');
INSERT INTO proveedor (nombre_Proveedor, telefono, correo, direccion) VALUES ('Suministros Express', '7012-3456', 'express@correo.com', 'Boulevard del Ejército');
INSERT INTO proveedor (nombre_Proveedor, telefono, correo, direccion) VALUES ('Importadora El Faro', '7899-8888', 'faro@correo.com', 'Colonia El Faro, casa 8');
INSERT INTO proveedor (nombre_Proveedor, telefono, correo, direccion) VALUES ('Distribuciones López', '7000-2222', 'lopez@correo.com', 'Final calle Real, Soyapango');
INSERT INTO proveedor (nombre_Proveedor, telefono, correo, direccion) VALUES ('Proveedora 24/7', '7111-3333', 'proveedora247@correo.com', 'Km 5 carretera a La Libertad');
INSERT INTO proveedor (nombre_Proveedor, telefono, correo, direccion) VALUES ('Comercial El Punto', '7003-4444', 'elpunto@correo.com', 'Frente a gasolinera Puma');
INSERT INTO proveedor (nombre_Proveedor, telefono, correo, direccion) VALUES ('Bodega Central', '7004-5555', 'central@correo.com', 'Zona franca, módulo 4');
INSERT INTO proveedor (nombre_Proveedor, telefono, correo, direccion) VALUES ('Proveedora Ligera', '7005-6666', 'ligera@correo.com', 'Calle al volcán, lote 9');
INSERT INTO proveedor (nombre_Proveedor, telefono, correo, direccion) VALUES ('Suministros Básicos', '7006-7777', 'basicos@correo.com', 'Barrio El Centro, local 1');
GO
INSERT INTO producto (nombre, descripcion, precio, unidad, estado, id_Proveedor) VALUES ('Lapicero Azul', 'Lapicero de tinta azul', 0.25, 'unidad', 1, 1);
INSERT INTO producto (nombre, descripcion, precio, unidad, estado, id_Proveedor) VALUES ('Cuaderno Rayado', 'Cuaderno escolar de 100 hojas', 1.50, 'unidad', 1, 2);
INSERT INTO producto (nombre, descripcion, precio, unidad, estado, id_Proveedor) VALUES ('Marcador Negro', 'Marcador permanente color negro', 0.75, 'unidad', 1, 3);
INSERT INTO producto (nombre, descripcion, precio, unidad, estado, id_Proveedor) VALUES ('Resma Papel', 'Resma de papel tamaño carta', 3.25, 'paquete', 1, 4);
INSERT INTO producto (nombre, descripcion, precio, unidad, estado, id_Proveedor) VALUES ('Tijeras Escolares', 'Tijeras para uso escolar', 1.10, 'unidad', 1, 5);
INSERT INTO producto (nombre, descripcion, precio, unidad, estado, id_Proveedor) VALUES ('Pegamento Blanco', 'Pegamento líquido escolar', 0.90, 'unidad', 1, 6);
INSERT INTO producto (nombre, descripcion, precio, unidad, estado, id_Proveedor) VALUES ('Carpeta Plástica', 'Carpeta tamaño oficio con broche', 1.20, 'unidad', 1, 7);
INSERT INTO producto (nombre, descripcion, precio, unidad, estado, id_Proveedor) VALUES ('Bolsa ZIP', 'Bolsa plástica con cierre', 0.60, 'unidad', 1, 8);
INSERT INTO producto (nombre, descripcion, precio, unidad, estado, id_Proveedor) VALUES ('Pila AA', 'Batería AA genérica', 0.85, 'unidad', 1, 9);
INSERT INTO producto (nombre, descripcion, precio, unidad, estado, id_Proveedor) VALUES ('Cinta Adhesiva', 'Cinta transparente para oficina', 0.95, 'unidad', 1, 10);
INSERT INTO producto (nombre, descripcion, precio, unidad, estado, id_Proveedor) VALUES ('Folder Manila', 'Folder tamaño carta color manila', 0.55, 'unidad', 1, 11);
INSERT INTO producto (nombre, descripcion, precio, unidad, estado, id_Proveedor) VALUES ('Corrector Líquido', 'Corrector blanco de pincel', 1.00, 'unidad', 1, 12);
INSERT INTO producto (nombre, descripcion, precio, unidad, estado, id_Proveedor) VALUES ('Marcador Fluorescente', 'Marcador amarillo fluorescente', 0.70, 'unidad', 1, 13);
INSERT INTO producto (nombre, descripcion, precio, unidad, estado, id_Proveedor) VALUES ('Clip Metálico', 'Caja de 100 clips metálicos', 0.40, 'caja', 1, 14);
GO
INSERT INTO movimiento_Inventario (id_Producto, cantidad, tipo_Movimiento)
VALUES
(1, 100, 'Entrada'), (2, 50, 'Entrada'), (3, 75, 'Entrada'), (4, 30, 'Entrada'),
(5, 60, 'Entrada'), (6, 40, 'Entrada'), (7, 90, 'Entrada'), (8, 20, 'Entrada'),
(9, 80, 'Entrada'), (10, 100, 'Entrada'), (11, 45, 'Entrada'), (12, 70, 'Entrada'),
(13, 55, 'Entrada'), (14, 120, 'Entrada'), (1, 10, 'Salida'), (2, 5, 'Salida'),
(3, 8, 'Salida'), (4, 3, 'Salida'), (5, 6, 'Salida'), (6, 4, 'Salida'),
(7, 9, 'Salida'), (8, 2, 'Salida'), (9, 8, 'Salida'), (10, 10, 'Salida'),
(11, 5, 'Salida'), (12, 7, 'Salida'), (13, 6, 'Salida'), (14, 12, 'Salida'),
(1, 50, 'Entrada'), (2, 25, 'Entrada'), (3, 35, 'Entrada'), (4, 15, 'Entrada'),
(5, 30, 'Entrada'), (6, 20, 'Entrada'), (7, 45, 'Entrada'), (8, 10, 'Entrada'),
(9, 40, 'Entrada'), (10, 50, 'Entrada'), (11, 22, 'Entrada'), (12, 35, 'Entrada');
GO






-- SOLO EJECUTAR CUANDO YA SE HAYA CREADO EL PRIMER O LOS PRIMEROS 3 USUARIOS
-- NO INICIAR AL PRINCIPIO
INSERT INTO detalle_Venta (id_Venta, id_Producto, cantidad, precio_Unitario) VALUES
(1, 1, 2, 0.25), (1, 2, 1, 1.50), (2, 3, 3, 0.75), (3, 4, 2, 3.25),
(4, 5, 1, 1.10), (5, 6, 2, 0.90), (6, 7, 1, 1.20), (7, 8, 3, 0.60),
(8, 9, 2, 0.85), (9, 10, 1, 0.95), (10, 11, 2, 0.55), (11, 12, 1, 1.00),
(12, 13, 2, 0.70), (13, 14, 1, 0.40), (14, 1, 4, 0.25), (15, 2, 2, 1.50),
(16, 3, 1, 0.75), (17, 4, 3, 3.25), (18, 5, 2, 1.10), (19, 6, 1, 0.90),
(20, 7, 2, 1.20), (1, 8, 1, 0.60), (2, 9, 2, 0.85), (3, 10, 1, 0.95),
(4, 11, 3, 0.55), (5, 12, 2, 1.00), (6, 13, 1, 0.70), (7, 14, 2, 0.40),
(8, 1, 1, 0.25), (9, 2, 2, 1.50), (10, 3, 1, 0.75), (11, 4, 2, 3.25),
(12, 5, 1, 1.10), (13, 6, 3, 0.90), (14, 7, 1, 1.20), (15, 8, 2, 0.60),
(16, 9, 1, 0.85), (17, 10, 2, 0.95), (18, 11, 1, 0.55), (19, 12, 2, 1.00);
GO


INSERT INTO venta (id_Usuario, total) VALUES
(1, 5.00), (2, 3.25), (2, 7.50), (1, 2.75), (2, 6.40),
(1, 4.90), (2, 8.10), (1, 3.30), (2, 9.99), (1, 1.50),
(2, 12.00), (1, 6.75), (2, 4.20), (1, 7.80), (2, 5.60),
(1, 10.00), (2, 2.40), (1, 3.90), (2, 6.60), (1, 8.25);
GO



select * from rol
select * from usuario
-- Consultas actualizadas
SELECT p.id_Producto, p.nombre, p.precio, p.descripcion, pr.nombre_Proveedor
FROM producto p
INNER JOIN proveedor pr ON p.id_Proveedor = pr.id_Proveedor;
GO

SELECT v.id_Venta, v.fecha, u.nombre_Usuario, v.total
FROM venta v
INNER JOIN usuario u ON v.id_Usuario = u.id_Usuario;
GO

SELECT dv.id_DetalleVenta, p.nombre, dv.cantidad, dv.precio_Unitario
FROM detalle_Venta dv
INNER JOIN producto p ON dv.id_Producto = p.id_Producto;
GO

SELECT m.id_Movimiento, p.nombre, m.tipo_Movimiento, m.cantidad, m.fecha_Registro
FROM movimiento_Inventario m
INNER JOIN producto p ON m.id_Producto = p.id_Producto;
GO