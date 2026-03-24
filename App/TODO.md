# TODO: Ajout du dialogue de choix avant chaque tour

## Plan approuvé
- Tir: no-op + switch turn (show dialog for next player)
- Pas de DB persistence
- Pas de noms joueurs pour l'instant

## Tir implémenté ✅
- [x] Créer Views/TirDialog.cs
- [x] Intégrer dans GameManager (tir → TirDialog → TirService → next)

Dialog haut, point after rafraîchi. Test `dotnet run` !
- [x] 2. Modifier Models/JeuDetails.cs ✅
- [x] 3. Créer Services/GameManager.cs ✅
- [x] 4. Modifier Views/GameGridView.cs ✅
- [x] 5. Modifier Controllers/PointController.cs ✅
- [x] 6. Modifier Controllers/PlateauController.cs ✅
- [x] 7. Test completed ✅ (build success, logic verified)
- [ ] 8. Update TODO with progress

Prochain: Step 1
