-- =========================================================================
-- Clínica Veterinaria Mascotas Costa Rica - Esquema SQLite (veterinaria.db)
-- Curso: Programación Avanzada (SC-701) - Caso Práctico #2
-- =========================================================================

PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Owners (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName TEXT NOT NULL CHECK (length(trim(FullName)) > 0),
    PhoneNumber TEXT NOT NULL CHECK (
        length(PhoneNumber) = 8
        AND PhoneNumber GLOB '[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'
    ),
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now'))
);

CREATE TABLE IF NOT EXISTS Pets (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    OwnerId INTEGER NOT NULL,
    Name TEXT NOT NULL CHECK (length(trim(Name)) > 0),
    Species TEXT NOT NULL CHECK (length(trim(Species)) > 0),
    Age INTEGER NOT NULL CHECK (Age >= 0),
    CONSTRAINT FK_Pets_Owners FOREIGN KEY (OwnerId)
        REFERENCES Owners (Id)
        ON DELETE RESTRICT
        ON UPDATE CASCADE
);

CREATE TABLE IF NOT EXISTS Appointments (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    PetId INTEGER NOT NULL,
    AppointmentDate TEXT NOT NULL, -- Formato: 'YYYY-MM-DD HH:MM'
    Reason TEXT NOT NULL CHECK (length(trim(Reason)) > 0),
    Notes TEXT NULL,
    Status TEXT NOT NULL DEFAULT 'Scheduled' CHECK (
        Status IN ('Scheduled', 'Completed', 'Cancelled')
    ),
    CONSTRAINT FK_Appointments_Pets FOREIGN KEY (PetId)
        REFERENCES Pets (Id)
        ON DELETE CASCADE
        ON UPDATE CASCADE,
    CONSTRAINT UQ_Appointments_Pet_DateTime UNIQUE (PetId, AppointmentDate)
);

CREATE INDEX IF NOT EXISTS IX_Pets_OwnerId ON Pets (OwnerId);
CREATE INDEX IF NOT EXISTS IX_Appointments_PetId_Date ON Appointments (PetId, AppointmentDate DESC);
CREATE INDEX IF NOT EXISTS IX_Appointments_Date ON Appointments (AppointmentDate);
