CREATE DATABASE ExoApi
GO

USE ExoApi
GO

CREATE TABLE Usuarios
    (
        Id INT IDENTITY PRIMARY KEY,
        Email VARCHAR(150) NOT NULL UNIQUE,
        Senha VARCHAR(150) NOT NULL
    )
GO

CREATE TABLE Projetos
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome VARCHAR(150) NOT NULL,
    Descricao VARCHAR(500) NULL,
    DataInicio DATE NULL,
    DataFim DATE NULL,
    Status VARCHAR(30) NOT NULL CONSTRAINT DF_Projetos_Status DEFAULT ('Pendente'),
    UsuarioId INT NULL CONSTRAINT FK_Projetos_Usuarios REFERENCES Usuarios(Id),
    CONSTRAINT CK_Projetos_Datas CHECK (DataFim IS NULL OR DataInicio IS NULL OR DataFim >= DataInicio)
)
