CREATE OR REPLACE VIEW v_details_jeux AS
SELECT 
    j.id_jeu,
    j.id_plateau,
    j.nb_joueur,
    j.date_creation,
    p.largeur,
    p.hauteur
FROM 
    jeux j
JOIN 
    plateau p ON j.id_plateau = p.id_plateau;