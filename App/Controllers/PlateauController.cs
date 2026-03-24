using App.Services;
using App.Models;
using App.Views;
using System;
using System.Windows.Forms;
using System.Linq;

namespace App.Controllers;

public class PlateauController
{
    private readonly PlateauService _plateauService = new PlateauService();
    private readonly JeuService _jeuService = new JeuService();
    // Nouveau service pour récupérer les détails combinés (Jeu + Plateau)
    private readonly JeuDetailsService _jeuDetailsService = new JeuDetailsService();

    public void CreerJeuComplet(int largeur, int hauteur)
    {
        try 
        {
            // 1. Valeur du nombre de joueurs en dur
            const int NB_JOUEURS = 2;

            // 2. ÉTAPE A : Créer le plateau et récupérer son ID
            int plateauId = _plateauService.EnregistrerNouveauPlateau(largeur, hauteur);

            // 3. ÉTAPE B : Créer le jeu lié à ce plateau spécifique
            Jeu jeuCree = _jeuService.CréerPartie(plateauId, NB_JOUEURS);

            // --- NOUVELLE LOGIQUE DEMANDÉE ---

            // 4. ÉTAPE C : Appeler le service JeuDetails pour récupérer les infos complètes (via la VUE SQL)
            // On utilise l'ID du jeu qu'on vient de créer
            JeuDetails detailsComplets = _jeuDetailsService.RecupererUnJeu(jeuCree.IdJeu);

            // 5. ÉTAPE D : Trouver le MainForm pour y injecter la grille
            // (C'est une méthode simple pour récupérer la fenêtre principale active)
            MainForm mainForm = Application.OpenForms.OfType<MainForm>().FirstOrDefault();

            if (mainForm != null)
            {
            // 6. ÉTAPE E : Créer la vue de dessin avec les détails récupérés
            GameGridView gameGrid = new GameGridView(detailsComplets);
            var gameManager = new App.Services.GameManager(detailsComplets);
            gameGrid.SetGameManager(gameManager);
            gameManager.ShowTurnDialog();

            // 7. ÉTAPE F : Demander au MainForm d'afficher la grille
            mainForm.AfficherGrilleDeJeu(gameGrid);
            }
            else
            {
                MessageBox.Show("Impossible de trouver la fenêtre principale pour dessiner la grille.", "Erreur d'affichage");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de la chaîne de création et dessin : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}