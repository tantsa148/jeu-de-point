using App.Controllers;
using System.Windows.Forms;
using System.Drawing;

namespace App.Views;

public partial class SidebarView : UserControl
{
    private readonly PlateauController _controller = new PlateauController();
    private Button btnNewGame;

    public SidebarView()
    {
        SetupDesign();
    }

    private void SetupDesign()
    {
        this.Dock = DockStyle.Left;
        this.Width = 200;
        this.BackColor = Color.FromArgb(45, 45, 48);

        btnNewGame = new Button()
        {
            Text = "Nouveau Jeu",
            Dock = DockStyle.Top,
            Height = 50,
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White
        };

        btnNewGame.Click += (s, e) => {
            using (var diag = new NewGameDialog())
            {
                if (diag.ShowDialog() == DialogResult.OK)
                {
                    _controller.CreerJeuComplet(diag.Largeur, diag.Hauteur);
                }
            }
        };

        this.Controls.Add(btnNewGame);
    }
}