using App.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace App.Views;

public partial class PointsOverlayView : UserControl
{
    private readonly JeuDetails _jeuDetails;
    private int _cellSize;
    private List<PointJoueur> _pointsADessiner = new List<PointJoueur>();
    private List<Marquer> _alignementsMarques = new List<Marquer>();

    public event EventHandler<PointEventArgs> PointClicked;

    public PointsOverlayView(JeuDetails details, int cellSize)
    {
        _jeuDetails = details;
        _cellSize = cellSize;
        
        InitializeComponent();
        this.Dock = DockStyle.Fill;
        this.BackColor = Color.Transparent;
        this.DoubleBuffered = true;
        
        this.Paint += PointsOverlayView_Paint;
        this.MouseClick += PointsOverlayView_MouseClick;
    }

    public void MettreAJourDonnees(List<PointJoueur> points, List<Marquer> marquages)
    {
        _pointsADessiner = points;
        _alignementsMarques = marquages;
        this.Invalidate(); 
    }

    private void PointsOverlayView_Paint(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        int gridWidth = (_jeuDetails.Largeur - 1) * _cellSize;
        int gridHeight = (_jeuDetails.Hauteur - 1) * _cellSize;
        
        // Centrage simple sans offset de panneau
        int startX = (this.Width - gridWidth) / 2;
        int startY = (this.Height - gridHeight) / 2;

        // 1. Dessin des lignes (Victoires)
        foreach (var m in _alignementsMarques)
        {
            Color couleur = (m.Joueur == 1) ? Color.Red : Color.Blue;
            using Pen pen = new Pen(Color.FromArgb(150, couleur), 6) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            
            g.DrawLine(pen, 
                startX + (m.X1 * _cellSize), startY + (m.Y1 * _cellSize),
                startX + (m.X5 * _cellSize), startY + (m.Y5 * _cellSize));
        }

        // 2. Dessin des pions
        foreach (var p in _pointsADessiner)
        {
            Brush brosse = (p.Joueur == 1) ? Brushes.Red : Brushes.Blue;
            int px = startX + (p.X * _cellSize);
            int py = startY + (p.Y * _cellSize);
            g.FillEllipse(brosse, px - 10, py - 10, 20, 20);
            g.DrawEllipse(Pens.Black, px - 10, py - 10, 20, 20);
        }
    }

    private void PointsOverlayView_MouseClick(object sender, MouseEventArgs e)
    {
        int gridWidth = (_jeuDetails.Largeur - 1) * _cellSize;
        int gridHeight = (_jeuDetails.Hauteur - 1) * _cellSize;
        int startX = (this.Width - gridWidth) / 2;
        int startY = (this.Height - gridHeight) / 2;

        int coordX = (int)Math.Round((float)(e.X - startX) / _cellSize);
        int coordY = (int)Math.Round((float)(e.Y - startY) / _cellSize);

        if (coordX >= 0 && coordX < _jeuDetails.Largeur && coordY >= 0 && coordY < _jeuDetails.Hauteur)
        {
            PointClicked?.Invoke(this, new PointEventArgs(coordX, coordY));
        }
    }
}

public class PointEventArgs : EventArgs
{
    public int GridX { get; }
    public int GridY { get; }
    public PointEventArgs(int x, int y) { GridX = x; GridY = y; }
}