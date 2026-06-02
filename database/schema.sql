-- =============================================================================
-- SpaceTech Catalog - Database Schema
-- =============================================================================
-- Creates the `spacetechcatalog` database and its three tables:
--   Usuarios, CategoriasImpacto, Tecnologias
--
-- The script is idempotent: every object uses an IF NOT EXISTS guard, so
-- re-running it against an existing database completes without error
-- (Requirements 3.11, 3.12 / Property 9).
--
-- Referential integrity is enforced with two foreign keys using
-- ON DELETE RESTRICT, which blocks deleting a category or user still
-- referenced by a technology (Requirement 3.4, 3.10 / Property 6).
-- =============================================================================

CREATE DATABASE IF NOT EXISTS spacetechcatalog
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE spacetechcatalog;

-- -----------------------------------------------------------------------------
-- Table: Usuarios (Requirement 3.2)
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Usuarios (
    Id        INT          NOT NULL AUTO_INCREMENT,
    Nome      VARCHAR(100) NOT NULL,
    Email     VARCHAR(150) NOT NULL,
    SenhaHash VARCHAR(255) NOT NULL,
    Perfil    VARCHAR(50)  NOT NULL,
    CriadoEm  DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (Id),
    UNIQUE KEY IX_Usuarios_Email (Email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- -----------------------------------------------------------------------------
-- Table: CategoriasImpacto (Requirement 3.3)
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS CategoriasImpacto (
    Id        INT          NOT NULL AUTO_INCREMENT,
    Nome      VARCHAR(100) NOT NULL,
    Descricao VARCHAR(255) NULL,
    Icone     VARCHAR(50)  NULL,
    PRIMARY KEY (Id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- -----------------------------------------------------------------------------
-- Table: Tecnologias (Requirement 3.4)
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Tecnologias (
    Id                        INT          NOT NULL AUTO_INCREMENT,
    Nome                      VARCHAR(150) NOT NULL,
    Descricao                 TEXT         NOT NULL,
    AnoOrigem                 INT          NULL,
    MissaoEspacialRelacionada VARCHAR(150) NULL,
    ImagemUrl                 VARCHAR(255) NULL,
    CategoriaImpactoId        INT          NOT NULL,
    CriadoEm                  DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CriadoPorUsuarioId        INT          NOT NULL,
    PRIMARY KEY (Id),
    KEY IX_Tecnologias_CategoriaImpactoId (CategoriaImpactoId),
    KEY IX_Tecnologias_CriadoPorUsuarioId (CriadoPorUsuarioId),
    CONSTRAINT FK_Tecnologias_CategoriasImpacto
        FOREIGN KEY (CategoriaImpactoId)
        REFERENCES CategoriasImpacto (Id)
        ON DELETE RESTRICT
        ON UPDATE RESTRICT,
    CONSTRAINT FK_Tecnologias_Usuarios
        FOREIGN KEY (CriadoPorUsuarioId)
        REFERENCES Usuarios (Id)
        ON DELETE RESTRICT
        ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
