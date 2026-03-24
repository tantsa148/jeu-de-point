namespace App.Views;

public partial class MainForm : Form
{
    private Panel mainContainer;

    public MainForm()
    {
        InitializeComponent();
        this.Size = new Size(1400, 900); // Plus grand pour grandes grilles
        this.AutoScroll = true;
        this.StartPosition = FormStartPosition.CenterScreen;

        // 1. La Sidebar à gauche
        var sidebar = new SidebarView();
        this.Controls.Add(sidebar);

        // 2. Le conteneur central qui prend tout le reste de l'espace
        mainContainer = new Panel();
        mainContainer.Dock = DockStyle.Fill;
        this.Controls.Add(mainContainer);
        mainContainer.BringToFront();
    }

    public void AfficherGrilleDeJeu(GameGridView gridView)
    {
        mainContainer.Controls.Clear(); // On vide le centre
        mainContainer.Controls.Add(gridView); // On ajoute la grille
    }
}