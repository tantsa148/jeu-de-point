using System.Windows.Forms;
using System.Drawing;

namespace App.Views;

public partial class NewGameDialog : Form
{
    public int Largeur => (int)numLargeur.Value;
    public int Hauteur => (int)numHauteur.Value;

    private NumericUpDown numLargeur;
    private NumericUpDown numHauteur;
    private Button btnOk;

    public NewGameDialog()
    {
        SetupLayout();
    }

    private void SetupLayout()
    {
        this.Text = "Nouveau Plateau";
        this.Size = new Size(250, 200);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.StartPosition = FormStartPosition.CenterParent;

        Label lblL = new Label() { Text = "Largeur:", Left = 20, Top = 20, Width = 80 };
        numLargeur = new NumericUpDown() { Left = 110, Top = 18, Width = 80, Minimum = 1, Value = 10 };
        
        Label lblH = new Label() { Text = "Hauteur:", Left = 20, Top = 60, Width = 80 };
        numHauteur = new NumericUpDown() { Left = 110, Top = 58, Width = 80, Minimum = 1, Value = 10 };

        btnOk = new Button() { Text = "Enregistrer", Left = 70, Top = 110, DialogResult = DialogResult.OK };
        
        this.Controls.AddRange(new Control[] { lblL, numLargeur, lblH, numHauteur, btnOk });
        this.AcceptButton = btnOk;
    }
}