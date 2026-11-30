CREATE TABLE IF NOT EXISTS Midias (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Titulo VARCHAR(200) NOT NULL,
    TipoMidia VARCHAR(20) NOT NULL,
    
    -- Campos específicos de cada subclasse
    AnoLancamento INT NULL,          -- Filme
    QuantidadeTemporadas INT NULL,   -- Serie
    Autor VARCHAR(150) NULL,         -- Livro

    CONSTRAINT CK_Midias_TipoMidia 
        CHECK (TipoMidia IN ('filme', 'serie', 'livro')),
    CONSTRAINT CK_Midias_Temporadas 
        CHECK (QuantidadeTemporadas IS NULL OR QuantidadeTemporadas > 0)
);

CREATE TABLE IF NOT EXISTS Reviews (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Nota INT NOT NULL,
    Descricao TEXT NOT NULL,
    MidiaId INT NOT NULL,

    CONSTRAINT FK_Reviews_Midias 
        FOREIGN KEY (MidiaId) REFERENCES Midias(Id) 
        ON DELETE CASCADE,
    CONSTRAINT CK_Reviews_Nota 
        CHECK (Nota >= 0 AND Nota <= 10)
);

CREATE INDEX IX_Reviews_MidiaId ON Reviews(MidiaId);