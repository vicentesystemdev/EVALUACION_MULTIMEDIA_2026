# Auditoría de dependencias

Inventario estático, no validación de ejecución. No se elimina ningún recurso. Cargas construidas mediante concatenación no pueden descartarse como no utilizadas.

| Archivo | Tipos relacionados |
|---|---|
| Assets/CampusGlitch/Editor/CGEditorWorldPreview.cs | CGCampusActor, CGGame, CGGuardianArt, CGLevelDesignV2, CGLevels, CGStore, CGWorld |
| Assets/CampusGlitch/Scripts/CGAbilities.cs | CGAbility, CGAbilityState, CGAbilityStats, CGProgress |
| Assets/CampusGlitch/Scripts/CGAbilityVisual.cs | CGAbilities, CGAbilityArt, CGHero, CGPowerImpact, CGStore |
| Assets/CampusGlitch/Scripts/CGAnimatedProp.cs |  |
| Assets/CampusGlitch/Scripts/CGAudio.cs | CGSettingsRuntime |
| Assets/CampusGlitch/Scripts/CGCamera2DRuntime.cs |  |
| Assets/CampusGlitch/Scripts/CGCampusActor.cs | CGCampusActors, CGCampusNPC, CGFrameAnimator, CGWorld |
| Assets/CampusGlitch/Scripts/CGCampusActors.cs | CGCampusActor, CGCampusNPC, CGEnemy, CGGuardianArt, CGWorld |
| Assets/CampusGlitch/Scripts/CGCampusDepthStage.cs | CGCampusVisual, CGLevelDesignV2, CGLevelOneStage, CGParallax, CGWorld |
| Assets/CampusGlitch/Scripts/CGCampusHUD.cs | CGAbilities, CGAbilityArt, CGArt, CGGuardianArt, CGHero, CGMenuTheme, CGSettingsRuntime, CGStore, CGTouch, CGWorld |
| Assets/CampusGlitch/Scripts/CGCampusMapUI.cs | CGAbilities, CGArt, CGAudio, CGControl, CGGame, CGGuardianArt, CGLevels, CGMapDesign, CGMenuTheme, CGSettingsArt, CGSettingsRuntime, CGStore, CGUIDraw |
| Assets/CampusGlitch/Scripts/CGCampusVisual.cs | CGCampusDepthStage, CGGuardianArt, CGLevelOneStage, CGParallax, CGWorld |
| Assets/CampusGlitch/Scripts/CGData.cs | CGAbilities, CGArt, CGControl, CGGuardianArt, CGLevelSpec, CGLevels, CGMissionSave, CGProgress, CGSettingsOptions, CGSettingsRuntime, CGStore, CGTouch |
| Assets/CampusGlitch/Scripts/CGEntities.cs | CGAbilities, CGAbilityState, CGAbilityVisual, CGArt, CGAudio, CGCamera, CGControl, CGEnemy, CGFrameAnimator, CGGame, CGGuardianArt, CGGuardianVisual, CGHero, CGParallax, CGPickup, CGPowerProjectile, CGSettingsRuntime, CGStore, CGSurface |
| Assets/CampusGlitch/Scripts/CGGame.cs | CGAbilities, CGArt, CGAudio, CGCamera2DRuntime, CGCampusHUD, CGCampusNPC, CGCampusVisual, CGControl, CGEnemy, CGGuardianArt, CGGuardianMenuArt, CGGuardianVisual, CGHero, CGInteractionV2, CGLevelDesignV2, CGLevels, CGMenuArtwork, CGMenuMotion, CGMenuNavigation, CGMenuTheme, CGMenuViewport, CGMultiplayer, CGRoomPhase, CGSettingsRuntime, CGSettingsWorldView, CGStore, CGSurface, CGTouch, CGUIDraw, CGWorld |
| Assets/CampusGlitch/Scripts/CGLevelOneStage.cs | CGCampusVisual, CGParallax, CGWorld |
| Assets/CampusGlitch/Scripts/CGMobileUI.cs | CGAudio, CGControl, CGGame, CGMenuTheme, CGMobileLocal, CGMobilePackage, CGMobilePhone, CGSettingsArt, CGSettingsRuntime, CGStore, CGTouch, CGUIDraw |
| Assets/CampusGlitch/Scripts/CGSettingsRuntime.cs | CGProgress, CGSettingsDraft, CGSettingsOptions, CGStore |
| Assets/CampusGlitch/Scripts/CGTouch.cs | CGMenuTheme, CGMenuViewport, CGStore, CGTouchArt |
| Assets/CampusGlitch/Scripts/CGWorld.cs | CGAmbientGlow, CGAnimatedProp, CGArt, CGAssistantFollow, CGCamera, CGCampusActors, CGCampusNPC, CGCampusStageV2, CGCampusVisual, CGEnemy, CGFrameAnimator, CGGame, CGHero, CGInteractionV2, CGLevelDesignV2, CGLevelLayout, CGLevelOneStage, CGLevelSpec, CGLevels, CGMarker, CGMovingPlatform, CGObjectiveGate, CGObjectiveSpec, CGParallax, CGPickup, CGStairSpec, CGStore, CGSurface, CGToolPickup |

Archivos inspeccionados: 6755. Recursos catalogados: 6490. Grupos de duplicados: 1312.

Bloqueos iniciales: funciones de integración LAN ausentes; interacción por X; tres fragmentos obligatorios; cámara sin límites Y; fondos repetidos; licencia/editor no conectado. El checkout CAMPUS_GLITCH es otro repositorio y su build anterior no contiene estos cambios.
