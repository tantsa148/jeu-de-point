using System;
using System.Drawing;
using System.Windows.Forms;
using App.Models;
using App.Services;

namespace App.Views;

public partial class TirDialog : Form
{
    public TirDialog(JeuDetails jeuDetails, int joueurNum)
    {
        InitializeComponent(jeuDetails, joueurNum);
    }

    private NumericUpDown numY;
    private Button btnOK;
    private Label lblInfo;
    private JeuDetails _jeuDetails;
    private int _joueurNum;
    private int _xTouch = -1;

    private void InitializeComponent(JeuDetails jeuDetails, int joueurNum)
    {
        _jeuDetails = jeuDetails;
        _joueurNum = joueurNum;

        this.Text = $"Tir du Joueur {_joueurNum}";
        this.Size = new Size(420, 250); // Plus large pour 0-9 boutons
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.StartPosition = FormStartPosition.Manual;
        this.Location = new Point((Screen.PrimaryScreen.WorkingArea.Width - this.Width) / 2, 20);
        this.MaximizeBox = false;
        this.MinimizeBox = false;

        lblInfo = new Label()
        {
            Text = "Choisissez X (0-9 touches) et Y vertical entier, puis OK.",
            Left = 20,
            Top = 20,
            Width = 300,
            Height = 30
        };

        Label lblY = new Label() { Text = $"Y vertical entier (0 à {_jeuDetails.Hauteur - 1}):", Left = 20, Top = 60, Width = 180 };
        numY = new NumericUpDown()
        {
            Left = 210,
            Top = 58,
            Width = 100,
            Minimum = 0,
            Maximum = _jeuDetails.Hauteur - 1,
            DecimalPlaces = 0,
            Increment = 1
        };

        // Buttons 0-9 for X
        int btnLeft = 25;
        for (int i = 0; i <= 9; i++)
        {
            Button btn = new Button()
            {
                Text = i.ToString(),
                Left = btnLeft,
                Top = 100,
                Width = 35, // Plus large boutons
                Height = 35,
                Tag = i
            };
            int index = i; // capture
            btn.Click += (s, e) => BtnX_Click(index);
            this.Controls.Add(btn);
            btnLeft += 40; // Espacement +
        }

        btnOK = new Button()
        {
            Text = "Tirer !",
            Left = 160,
            Top = 150,
            Width = 100,
            Height = 35
        };
        btnOK.Click += BtnOK_Click;

        this.Controls.AddRange(new Control[] { lblInfo, lblY, numY, btnOK });
        this.AcceptButton = btnOK;
    }

    private void BtnX_Click(int x)
    {
        _xTouch = x;
        lblInfo.Text = $"X sélectionné: {_xTouch}, Y: {numY.Value}";
    }

    private void BtnOK_Click(object sender, EventArgs e)
    {
        if (_xTouch == -1)
        {
            MessageBox.Show("Sélectionnez X (0-9) d'abord !");
            return;
        }

        int y = (int)numY.Value;

        // Pas de calc ici, TirService gère
        TirService tirService = new TirService();
        tirService.EffectuerTir(_xTouch, y, _joueurNum, _jeuDetails);

        MessageBox.Show($"Tir vers X={_xTouch} (touch) Y={y} (règle de 3 dans service) !", "Tir");

        this.DialogResult = DialogResult.OK;
        this.Close();
    }
}
