using System;
using System.Drawing;
using System.Windows.Forms;

namespace App.Views;

public partial class TurnChoiceDialog : Form
{
    public string Choice { get; private set; } = "";

    private Button btnPoint, btnTir;

    public TurnChoiceDialog(int joueurNum)
    {
        this.Text = $"Tour du Joueur {joueurNum}";
        this.Size = new Size(300, 150);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.StartPosition = FormStartPosition.Manual;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Location = new Point((Screen.PrimaryScreen.WorkingArea.Width - this.Width) / 2, 20); // Centré horizontal, haut écran

        Label lbl = new Label()
        {
            Text = "Choisissez votre action:",
            Left = 20,
            Top = 20,
            Width = 260,
            TextAlign = ContentAlignment.MiddleCenter
        };

        btnPoint = new Button()
        {
            Text = "Mettre un point",
            Left = 30,
            Top = 60,
            Width = 120,
            Height = 35,
            DialogResult = DialogResult.None
        };
        btnPoint.Click += BtnPoint_Click;

        btnTir = new Button()
        {
            Text = "Tirer",
            Left = 160,
            Top = 60,
            Width = 100,
            Height = 35,
            DialogResult = DialogResult.None
        };
        btnTir.Click += BtnTir_Click;

        this.Controls.AddRange(new Control[] { lbl, btnPoint, btnTir });
    }

    private void BtnPoint_Click(object? sender, EventArgs e)
    {
        Choice = "point";
        this.DialogResult = DialogResult.OK;
        this.Close();
    }

    private void BtnTir_Click(object? sender, EventArgs e)
    {
        Choice = "tir";
        this.DialogResult = DialogResult.OK;
        this.Close();
    }
}
