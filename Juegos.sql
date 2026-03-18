CREATE DATABASE JuegosDB
GO

USE JuegosDB
GO

CREATE TABLE Categorias (
	Id     INT IDENTITY(1,1) NOT NULL,
	Nombre VARCHAR(100)      NOT NULL
)
GO

CREATE TABLE Juegos (
	Id          INT IDENTITY(1,1) NOT NULL,
	Titulo      VARCHAR(200)      NOT NULL,
	Genero      VARCHAR(100)      NOT NULL,
	Anio        INT               NOT NULL,
	CategoriaId INT               NOT NULL,
	FOREIGN KEY (CategoriaId) REFERENCES Categorias(Id)
)
GO

INSERT INTO Categorias (Nombre)
VALUES
	('Accion'),
	('Aventura'),
	('Terror')
GO

INSERT INTO Juegos (Titulo, Genero, Anio, CategoriaId)
VALUES
	('The Legend of Zelda',   'Aventura',      1986, 2),
	('Minecraft',             'Supervivencia', 2011, 2),
	('God of War',            'Accion',        2018, 1),
	('GTA VI',                'Accion',        2026, 1),
	('Resident Evil Requiem', 'Terror',        2026, 3)
GO

SELECT * FROM Categorias
GO

SELECT j.Id, j.Titulo, j.Genero, j.Anio, c.Nombre AS Categoria
FROM Juegos j
INNER JOIN Categorias c ON j.CategoriaId = c.Id
GO