# SUPER FAST Pong!: changelog 2026-12-16 (d), icons and names (#SOCIAL1, #APP-ID1)

### Summary
```
Icons to Leo's pages (#SOCIAL1); names (#APP-ID1)
```

### Description
```
ICONS (#SOCIAL1). Leo: the icons of his pages in every game, the same way.
- Game screen (this game has no menu): three icons at the bottom right: osakastudios.itch.io, Instagram and YouTube. Mouse only.
- New settings asset, SuperFastPongSettings (Tools > SUPER FAST Pong Settings): Social Icons = Hidden or Shown, live, as in his other games. Which ones, their order and their links: (e).
NAMES (#APP-ID1). Player Settings: the identifier (it goes inside the Mac build) is now com.OsakaStudios.SuperFastPong; it was com.DefaultCompany.Pong. The two Windows Store names, left over from a template, say the game's name. The folder of the saves and options does not change: nobody loses anything.
```

- **Checked:** compiles with 0 errors; the screen drawn in Unity with the icons shown. Only new objects entered the scene. Not tried in Play.
- **To undo:** revert the scene and `ProjectSettings.asset`; delete `MenuSocialLink.cs`, `MenuSocialLinksVisibility.cs`, `SuperFastPongSettings.cs`, its menu, `Assets/Resources/SuperFastPongSettings.asset` and `Assets/UI/Social`.

### To test (Leo)
- [x] OK (Leo, 2026-12-16: "Resto todo OK"). The icons: see changelog (e).
