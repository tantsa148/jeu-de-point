namespace App.Views;

partial class PointsOverlayView
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        
        // --- CONFIGURATION CRUCIALE POUR LA SUPERPOSITION ---
        this.BackColor = System.Drawing.Color.Transparent; // Fond transparent
        this.DoubleBuffered = true; // Évite les scintillements
        this.Dock = System.Windows.Forms.DockStyle.Fill; // Prend toute la place du parent
    }
}