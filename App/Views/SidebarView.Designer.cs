namespace App.Views;

partial class SidebarView
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.SuspendLayout();
        this.Name = "SidebarView";
        this.Size = new System.Drawing.Size(200, 600);
        this.ResumeLayout(false);
    }
}