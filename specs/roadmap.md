# Hoja de ruta

Las specs se desarrollan una a una, en orden numérico. Los números no se renumeran. El estado vigente es el del encabezado de cada `spec.md`.

| # | Spec | Depende de | Plataformas |
|---|---|---|---|
| 001 | [project-foundation](features/001-project-foundation/spec.md) | — | Android, Windows |
| 002 | [settings-localization-theme](features/002-settings-localization-theme/spec.md) | 001 | Android, Windows |
| 003 | [hidden-storage-engine](features/003-hidden-storage-engine/spec.md) | 001 | Android, Windows |
| 004 | [pin-setup-unlock](features/004-pin-setup-unlock/spec.md) | 002, 003 | Android, Windows |
| 005 | [auto-lock](features/005-auto-lock/spec.md) | 004 | Android, Windows |
| 006 | [screen-privacy](features/006-screen-privacy/spec.md) | 004 | Android, Windows |
| 007 | [intrusion-log](features/007-intrusion-log/spec.md) | 004 | Android, Windows |
| 008 | [biometric-unlock](features/008-biometric-unlock/spec.md) | 004, 005, 007 | Android, Windows |
| 009 | [home-and-folders](features/009-home-and-folders/spec.md) | 003, 004 | Android, Windows |
| 010 | [import-files](features/010-import-files/spec.md) | 005, 009 | Android, Windows |
| 011 | [remove-originals-after-import](features/011-remove-originals-after-import/spec.md) | 010 | Android, Windows |
| 012 | [folder-view-sort-rename](features/012-folder-view-sort-rename/spec.md) | 010 | Android, Windows |
| 013 | [media-viewer](features/013-media-viewer/spec.md) | 005, 012 | Android, Windows |
| 014 | [trash](features/014-trash/spec.md) | 012 | Android, Windows |
| 015 | [move-copy-files](features/015-move-copy-files/spec.md) | 012 | Android, Windows |
| 016 | [export](features/016-export/spec.md) | 005, 012, 013 | Android, Windows |
| 017 | [user-screen](features/017-user-screen/spec.md) | 002, 009 | Android, Windows |
| 018 | [app-icon-switch](features/018-app-icon-switch/spec.md) | 017 | Solo Android |
| 019 | [options-screen](features/019-options-screen/spec.md) | 005, 006, 007, 008, 011, 014 | Android, Windows |
| 020 | [forgot-pin-reset](features/020-forgot-pin-reset/spec.md) | 004, 019 | Android, Windows |

## Dependencias

Además de la columna anterior, cada spec lista en su encabezado los ADR que necesita.

```mermaid
graph LR
    001 --> 002 & 003
    002 & 003 --> 004
    004 --> 005 & 006 & 007
    004 & 005 & 007 --> 008
    003 & 004 --> 009
    005 & 009 --> 010
    010 --> 011 & 012
    005 & 012 --> 013
    012 --> 014 & 015
    005 & 012 & 013 --> 016
    002 & 009 --> 017
    017 --> 018
    005 & 006 & 007 & 008 & 011 & 014 --> 019
    004 & 019 --> 020
```

## Futuro

Fuera de alcance, sin spec:

- Foto del intruso.
- PIN señuelo.
- Icono y nombre disfrazados.
- Búsqueda.
- Favoritos.
- Estadísticas de almacenamiento.
- Compartir hacia Vault desde otras apps.
- Copia de seguridad.
- Subcarpetas.
- Notas de texto.
- iOS.
- Cifrado real del contenido (exige cambiar la constitución §2 y un ADR).
