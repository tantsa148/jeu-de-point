create database jeu_point;

CREATE TABLE plateau (
    id_plateau SERIAL PRIMARY KEY,
    largeur INT NOT NULL, -- Anciennement x (ex: 10)
    hauteur INT NOT NULL  -- Anciennement y (ex: 10)
);
CREATE TABLE jeux (
    id_jeu SERIAL PRIMARY KEY,      -- Identifiant unique de la partie
    id_plateau INT,                -- Référence au plateau utilisé
    nb_joueur INT,  -- Capacité maximale
    date_creation TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    
    -- Clé étrangère pour s'assurer que le plateau existe
    CONSTRAINT fk_plateau 
        FOREIGN KEY (id_plateau) 
        REFERENCES plateau(id_plateau) 
);
CREATE TABLE point (
    id_point SERIAL PRIMARY KEY,
    x INT NOT NULL,
    y INT NOT NULL,
    joueur INT NOT NULL, -- ID du joueur (ou numéro 1, 2, 3...)
    id_jeux INT NOT NULL,
    
    -- Contrainte pour l'intégrité avec la table jeux
    CONSTRAINT fk_jeux
        FOREIGN KEY (id_jeux)
        REFERENCES jeux(id_jeu)
);
CREATE TABLE tir (
    id_tir SERIAL PRIMARY KEY,
    x INT NOT NULL,
    y INT NOT NULL,
    joueur INT NOT NULL, -- ID du joueur (ou numéro 1, 2, 3...)
    id_jeux INT NOT NULL,
    
    -- Contrainte pour l'intégrité avec la table jeux
    CONSTRAINT fk_jeux
        FOREIGN KEY (id_jeux)
        REFERENCES jeux(id_jeu)
);

-- Ou si vous recréez la table :
CREATE TABLE marquer (
    id_marquer SERIAL PRIMARY KEY,
    id_jeux INTEGER NOT NULL,
    joueur INTEGER NOT NULL, -- 1 pour Joueur 1, 2 pour Joueur 2
    x1 INT, y1 INT,
    x2 INT, y2 INT,
    x3 INT, y3 INT,
    x4 INT, y4 INT,
    x5 INT, y5 INT,
    CONSTRAINT fk_jeux_marquer FOREIGN KEY (id_jeux) REFERENCES jeux(id_jeu) ON DELETE CASCADE
);