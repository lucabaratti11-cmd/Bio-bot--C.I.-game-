# Bio-bot — C.I. Game

Progetto Unity 2D Top Down Action Co-op per due giocatori sullo stesso PC.

## Modulo 1 incluso

- Movimento 2D con Rigidbody2D.
- Tastiera condivisa: P1 WASD, P2 frecce direzionali.
- Supporto a due gamepad tramite Unity Input System.
- Camera ortografica che segue il punto medio dei giocatori e adatta lo zoom alla distanza.
- Placeholder grafici originali e sostituibili per due personaggi e un tile di pavimento.

## Requisiti

- Unity Hub e una versione Unity LTS recente.
- Template **2D Core**.
- Package **Input System** installato da Window > Package Manager.
- Package **Vector Graphics** per importare gli SVG placeholder.
- In Edit > Project Settings > Player > Active Input Handling selezionare **Input System Package (New)** oppure **Both**, quindi riavviare l'Editor.

## Asset placeholder inclusi

Tutti gli SVG qui presenti sono disegni originali creati per questo prototipo, senza dipendenze da sprite di terzi.

- `Assets/Art/Sprites/Characters/player_01_placeholder.svg` — personaggio blu, 56 × 44.
- `Assets/Art/Sprites/Characters/player_02_placeholder.svg` — personaggio viola, 56 × 44.
- `Assets/Art/Tiles/Floor/floor_stone_placeholder.svg` — tile pavimento in pietra, 32 × 32.

Sono placeholder temporanei: sostituisci i file mantenendo gli stessi nomi oppure aggiorna lo SpriteRenderer. Per sostituirli con PNG, imposta Texture Type = Sprite (2D and UI), Filter Mode = Point (no filter) e Compression = None.

## Setup rapido

1. Crea o apri un progetto Unity 2D.
2. Copia la cartella `Assets` di questa repository nel progetto Unity, oppure clona la repository direttamente nella cartella di progetto.
3. Installa i package **Input System** e **Vector Graphics** da Package Manager.
4. Crea due GameObject Player con SpriteRenderer, Rigidbody2D e Collider2D.
5. Trascina lo sprite `player_01_placeholder` sullo SpriteRenderer del Player 1 e `player_02_placeholder` sul Player 2.
6. Aggiungi `CoopPlayerController` a entrambi. Imposta Player Number rispettivamente a 1 e 2.
7. Crea un GameObject Floor con SpriteRenderer, assegna `floor_stone_placeholder` e scala il pavimento per coprire l'arena. Per una mappa più grande crea un Tile Palette e un Tile asset usando questo sprite.
8. Assegna a entrambi i giocatori il layer Player e disattiva Player / Player in Physics 2D.
9. Aggiungi `CoopCameraController` alla Main Camera e assegna i Transform dei due player.
10. Premi Play: P1 usa WASD, P2 usa le frecce. I gamepad collegati sono assegnati in ordine: primo a P1, secondo a P2.

## Importazione sprite

Per gli SVG, installa Vector Graphics e verifica che Unity li importi come Sprite. Imposta Pixels Per Unit in modo coerente tra personaggi e pavimento (per esempio 32). Gli SVG possono essere ridimensionati senza perdita di definizione.

## Struttura

```
Assets/
  Art/
    Sprites/Characters/
      player_01_placeholder.svg
      player_02_placeholder.svg
    Tiles/Floor/
      floor_stone_placeholder.svg
  Scripts/
    Camera/
      CoopCameraController.cs
    Player/
      CoopPlayerController.cs
      PlayerSetupNotes.md
```

## Licenza degli placeholder

Gli asset SVG sono originali e realizzati appositamente per questo repository. Puoi modificarli e sostituirli liberamente nel progetto.

## Prossimi moduli

1. Statistiche e selezione delle quattro classi tramite ScriptableObjects.
2. Attacchi, skill, cooldown e surriscaldamento.
3. Teletrasporto cooperativo, danni, down e revive.
4. Nemici, boss e modalità raid / tower defense.
5. UI, timer e bilanciamento delle sessioni da 5 minuti.

Il codice di questo primo modulo è una base di movimento e inquadratura: non implementa ancora dash, scambio di posizione, attacchi o sistema HP.
