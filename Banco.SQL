CREATE TABLE Midias (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Titulo NVARCHAR(200) NOT NULL,
    TipoMidia NVARCHAR(50) NOT NULL, -- 'Filme', 'Livro', 'Serie'
    
    -- Campos específicos
    AnoLancamento INT NULL,          -- Usado por Filme
    Autor NVARCHAR(150) NULL,        -- Usado por Livro
    QuantidadeTemporadas INT NULL,   -- Usado por Serie

    CONSTRAINT CK_Midias_TipoMidia CHECK (TipoMidia IN ('Filme', 'Livro', 'Serie'))
);