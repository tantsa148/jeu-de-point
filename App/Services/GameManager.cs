using App.Models;
using App.Views;
using System;

namespace App.Services;

public class GameManager
{
    public JeuDetails Details { get; }
    public bool CanPlace => Details.IsPlacementMode;

    public event Action? TurnEnded;

    public GameManager(JeuDetails details)
    {
        Details = details ?? throw new ArgumentNullException(nameof(details));
        // Init first turn
        Details.CurrentJoueur = 1;
    }

    public void ShowTurnDialog()
    {
        while (true)
        {
            using var dialog = new TurnChoiceDialog(Details.CurrentJoueur);
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                if (dialog.Choice == "point")
                {
                    Details.IsPlacementMode = true;
                    break;
                }
                else // "tir"
                {
                    // Tir dialog
                    using var tirDialog = new App.Views.TirDialog(Details, Details.CurrentJoueur);
                    if (tirDialog.ShowDialog() == DialogResult.OK)
                    {
                        // Tir effectué, next turn
                    }
                    NextTurn();
                    continue;
                }
            }
            // Cancel: retry same player
        }
        TurnEnded?.Invoke();
    }

    public void AfterPlacement()
    {
        Details.IsPlacementMode = false;
        NextTurn();
        ShowTurnDialog();
    }

    private void NextTurn()
    {
        Details.CurrentJoueur = ((Details.CurrentJoueur % Details.NbJoueur) + 1);
        Details.IsPlacementMode = false;
    }
}
