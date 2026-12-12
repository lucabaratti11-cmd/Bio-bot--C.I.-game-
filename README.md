# Bio-bot — C.I. Game

Progetto Unity 2D Top Down Action Co-op per due giocatori sullo stesso PC.

## Modulo 1 incluso

- Movimento 2D con Rigidbody2D.
- Tastiera condivisa: P1 WASD, P2 frecce direzionali.
- Supporto a due gamepad tramite Unity Input System.
- Camera ortografica che segue il punto medio dei giocatori e adatta lo zoom alla distanza.
- Note per disattivare le collisioni Player / Player.

## Requisiti

- Unity Hub e una versione Unity LTS recente.
- Template **2D Core**.
- Package **Input System** installato da Window > Package Manager.
- In Edit > Project Settings > Player > Active Input Handling selezionare **Input System Package (New)** oppure **Both**, quindi riavviare l'Editor.

## Setup rapido

1. Crea o apri un progetto Unity 2D.
2. Copia la cartella `Assets/Scripts` in `Assets/` del progetto.
3. Crea due GameObject Player con SpriteRenderer, Rigidbody2D e Collider2D.
4. Aggiungi `CoopPlayerController` a entrambi. Imposta Player Number rispettivamente a 1 e 2.
5. Assegna a entrambi il layer Player e disattiva Player / Player in Physics 2D.
6. Aggiungi `CoopCameraController` alla Main Camera.
7. Trascina i Transform dei due player nei campi Player One e Player Two.
8. Premi Play: P1 usa WASD, P2 usa le frecce. I gamepad collegati sono assegnati in ordine: primo a P1, secondo a P2.

## Sprite gratuiti con licenza CC0

Per i prototipi usa risorse Kenney, rilasciate come CC0 (utilizzabili anche in progetti commerciali, senza obbligo di attribuzione):

- https://kenney.nl/assets/tiny-dungeon
- https://kenney.nl/assets/roguelike-characters
- Licenza e termini: https://kenney.nl/support

Scarica un pack, estrai i PNG e importa le immagini in Unity trascinandole nella cartella `Assets/Art/Sprites`. Seleziona ogni texture e imposta:
- Texture Type: Sprite (2D and UI)
- Sprite Mode: Single (oppure Multiple per uno spritesheet)
- Filter Mode: Point (no filter) per pixel art
- Compression: None
- Pixels Per Unit: mantieni lo stesso valore per tutti gli sprite (es. 16 o 32)

Nota: i pacchetti grafici sono indicati come sorgenti esterne da scaricare. Non sono inclusi binari sprite in questo commit.

## Struttura

```
Assets/
  Scripts/
    Camera/
      CoopCameraController.cs
    Player/
      CoopPlayerController.cs
      PlayerSetupNotes.md
```

## Prossimi moduli

1. Statistiche e selezione delle quattro classi tramite ScriptableObjects.
2. Attacchi, skill, cooldown e surriscaldamento.
3. Teletrasporto cooperativo, danni, down e revive.
4. Nemici, boss e modalità raid / tower defense.
5. UI, timer e bilanciamento delle sessioni da 5 minuti.

Il codice di questo primo modulo è una base di movimento e inquadratura: non implementa ancora dash, scambio di posizione, attacchi o sistema HP.
