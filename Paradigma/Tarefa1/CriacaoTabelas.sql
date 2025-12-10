-- =============================
-- 1. Criar o banco de dados
-- =============================
USE master;
GO

CREATE DATABASE Paradigma;
GO

-- =============================
-- 2. Selecionar o banco
-- =============================
USE Paradigma;
GO

-- =============================
-- 3. Criar tabela Departamento
-- =============================
CREATE TABLE Departamento (
    Id INT PRIMARY KEY,
    Nome VARCHAR(100) NOT NULL
);
GO

-- =============================
-- 4. Criar tabela Pessoa
-- =============================
CREATE TABLE Pessoa (
    Id INT PRIMARY KEY,
    Nome VARCHAR(100) NOT NULL,
    Salario DECIMAL(18,2) NOT NULL,
    DeptId INT NOT NULL,
    CONSTRAINT FK_Pessoa_Departamento
        FOREIGN KEY (DeptId) REFERENCES Departamento(Id)
);
GO


INSERT INTO Departamento (Id, Nome) VALUES
(1, 'TI'),
(2, 'Vendas');

INSERT INTO Pessoa (Id, Nome, Salario, DeptId) VALUES
(1, 'Joe',   70000, 1),
(2, 'Henry', 80000, 2),
(3, 'Sam',   60000, 2),
(4, 'Max',   90000, 1);