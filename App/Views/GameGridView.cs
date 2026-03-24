using App.Models;
using App.Services;
using App.Controllers;
using App.Data.Repositories;
using System.Drawing;
using System.Windows.Forms;

namespace App.Views;

public partial class GameGridView : UserControl
{
    private readonly JeuDetails _jeuDetails;
    private GameManager _gameManager;
    private int CellSize = 25; // Réduit pour grandes grilles (scroll auto si besoin)
    private PointsOverlayView _pointsOverlay;

    // On utilise le PointController d'origine
    private readonly PointController _pointController = new PointController();
    private readonly PointService _pointService = new PointService();
    private readonly MarquerRepository _marquerRepo = new MarquerRepository();

    public void SetGameManager(GameManager manager)
    {
        _gameManager = manager;
        _gameManager.TurnEnded += Rafraichir;
        UpdateOverlayState();
    }

    public GameGridView(JeuDetails details)
    {
        _jeuDetails = details;
        InitializeComponent();
        this.Dock = DockStyle.Fill;
        this.BackColor = Color.White;
        this.Paint += GameGridView_Paint_Fond;

        InitialiserSuperposition();
    }

    private void InitialiserSuperposition()
    {
        _pointsOverlay = new PointsOverlayView(_jeuDetails, CellSize);
        _pointsOverlay.PointClicked += (s, e) => {
            if (_gameManager == null || !_gameManager.CanPlace)
            {
                MessageBox.Show("Attendez votre tour de placement !");
                return;
            }
            try {
                // On repasse à la méthode classique JouerCoup
                _pointController.JouerCoup(e.GridX, e.GridY, _jeuDetails);
                Rafraichir();
                _gameManager.AfterPlacement();
            } catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
        };
        this.Controls.Add(_pointsOverlay);
        _pointsOverlay.BringToFront();
        Rafraichir();
    }

    private void Rafraichir()
    {
        UpdateOverlayState();
        var pts = _pointService.RecupererPoints(_jeuDetails.IdJeu);
        var mqr = _marquerRepo.GetByJeu(_jeuDetails.IdJeu);
        _pointsOverlay.MettreAJourDonnees(pts, mqr);
    }

    private void UpdateOverlayState()
    {
        if (_gameManager != null)
        {
            _pointsOverlay.Enabled = _gameManager.CanPlace;
        }
    }

    private void GameGridView_Paint_Fond(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        int gridWidth = (_jeuDetails.Largeur - 1) * CellSize;
        int gridHeight = (_jeuDetails.Hauteur - 1) * CellSize;
        int startX = (this.Width - gridWidth) / 2;
        int startY = (this.Height - gridHeight) / 2;

        using Pen pen = new Pen(Color.Gainsboro, 1);
        for (int i = 0; i < _jeuDetails.Largeur; i++)
            g.DrawLine(pen, startX + (i * CellSize), startY, startX + (i * CellSize), startY + gridHeight);
        for (int j = 0; j < _jeuDetails.Hauteur; j++)
            g.DrawLine(pen, startX, startY + (j * CellSize), startX + gridWidth, startY + (j * CellSize));
    }
}