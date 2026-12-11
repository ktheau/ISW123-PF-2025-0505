CREATE DATABASE clubnatacion2_0;
GO
USE clubnatacion2_0;
GO

CREATE TABLE USUARIOS (
    id int identity(1,1) primary key,
    username nvarchar(50) not null,
    password nvarchar(50) not null,
    rol nvarchar(20) not null
);
GO

CREATE TABLE ALUMNOS (
    id int identity(1,1) primary key,
    nombre nvarchar(100) not null,
    apellido nvarchar(100) not null,
    edad int not null,
    categoria nvarchar(50) not null,
    telefono nvarchar(20),
    fecha_inscripcion date not null
);
GO

ALTER TABLE ALUMNOS ADD pago_inscripcion BIT DEFAULT 0;
ALTER TABLE ALUMNOS ADD correo NVARCHAR(100);

CREATE TABLE HORARIOS (
    id int identity(1,1) primary key,
    id_alumno int not null,
    dia_semana nvarchar(20) not null,
    hora_inicio time not null,
    hora_fin time not null,
    categoria nvarchar(50) not null,
    foreign key (id_alumno) references ALUMNOS(id)
);
GO

CREATE TABLE MENSUALIDADES (
    id int identity(1,1) primary key,
    id_alumno int not null,
    mes nvarchar(20) not null,
    anio int not null,
    monto decimal(10,2) not null,
    estado nvarchar(20) not null,
    fecha_pago date,
    foreign key (id_alumno) references ALUMNOS(id)
);
GO

CREATE TABLE COMPETENCIAS (
    id int identity(1,1) primary key,
    nombre nvarchar(100) not null,
    fecha date not null,
    lugar nvarchar(100) not null,
    categoria nvarchar(50) not null
);
GO

CREATE TABLE RESULTADOS (
    id int identity(1,1) primary key,
    id_competencia int not null,
    id_alumno int not null,
    estilo nvarchar(50) not null,
    tiempo time not null,
    posicion int not null,
    foreign key (id_competencia) references COMPETENCIAS(id),
    foreign key (id_alumno) references ALUMNOS(id)
);
GO

INSERT INTO USUARIOS (username, password, rol) VALUES ('admin', '1234', 'administrador');
INSERT INTO USUARIOS (username, password, rol) VALUES ('entrenador', '1234', 'entrenador');
GO

INSERT INTO ALUMNOS (nombre, apellido, edad, categoria, telefono, fecha_inscripcion) VALUES ('juan', 'perez', 10, 'infantil', '555-0101', '2024-01-15');
INSERT INTO ALUMNOS (nombre, apellido, edad, categoria, telefono, fecha_inscripcion) VALUES ('maria', 'lopez', 14, 'juvenil', '555-0102', '2024-02-20');
INSERT INTO ALUMNOS (nombre, apellido, edad, categoria, telefono, fecha_inscripcion) VALUES ('carlos', 'gomez', 18, 'mayor', '555-0103', '2024-03-10');
INSERT INTO ALUMNOS (nombre, apellido, edad, categoria, telefono, fecha_inscripcion) VALUES ('ana', 'martinez', 12, 'infantil', '555-0104', '2024-04-05');
GO

INSERT INTO HORARIOS (id_alumno, dia_semana, hora_inicio, hora_fin, categoria) VALUES (1, 'lunes', '15:00', '16:30', 'infantil');
INSERT INTO HORARIOS (id_alumno, dia_semana, hora_inicio, hora_fin, categoria) VALUES (2, 'martes', '16:30', '18:00', 'juvenil');
INSERT INTO HORARIOS (id_alumno, dia_semana, hora_inicio, hora_fin, categoria) VALUES (3, 'miercoles', '18:00', '19:30', 'mayor');
INSERT INTO HORARIOS (id_alumno, dia_semana, hora_inicio, hora_fin, categoria) VALUES (4, 'jueves', '15:00', '16:30', 'infantil');
GO

INSERT INTO MENSUALIDADES (id_alumno, mes, anio, monto, estado, fecha_pago) VALUES (1, 'enero', 2024, 50.00, 'pagado', '2024-01-05');
INSERT INTO MENSUALIDADES (id_alumno, mes, anio, monto, estado, fecha_pago) VALUES (2, 'enero', 2024, 50.00, 'pendiente', null);
INSERT INTO MENSUALIDADES (id_alumno, mes, anio, monto, estado, fecha_pago) VALUES (3, 'febrero', 2024, 60.00, 'pagado', '2024-02-10');
INSERT INTO MENSUALIDADES (id_alumno, mes, anio, monto, estado, fecha_pago) VALUES (4, 'febrero', 2024, 50.00, 'pendiente', null);
GO

INSERT INTO COMPETENCIAS (nombre, fecha, lugar, categoria) VALUES ('copa nacional', '2024-06-15', 'piscina olimpica', 'juvenil');
INSERT INTO COMPETENCIAS (nombre, fecha, lugar, categoria) VALUES ('torneo interescolar', '2024-07-20', 'club acuatico', 'infantil');
GO

INSERT INTO RESULTADOS (id_competencia, id_alumno, estilo, tiempo, posicion) VALUES (1, 2, 'libre', '00:01:15', 1);
INSERT INTO RESULTADOS (id_competencia, id_alumno, estilo, tiempo, posicion) VALUES (1, 3, 'mariposa', '00:01:10', 2);
INSERT INTO RESULTADOS (id_competencia, id_alumno, estilo, tiempo, posicion) VALUES (2, 1, 'espalda', '00:01:20', 1);
GO

SELECT * FROM USUARIOS;
SELECT * FROM ALUMNOS;
SELECT * FROM HORARIOS;
SELECT * FROM MENSUALIDADES;
SELECT * FROM COMPETENCIAS;
SELECT * FROM RESULTADOS;
GO