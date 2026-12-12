# Setup dei Player

1. Crea un GameObject vuoto chiamato `Player 1`.
2. Aggiungi uno SpriteRenderer e assegna lo sprite scelto.
3. Aggiungi un Rigidbody2D:
   - Body Type: Dynamic
   - Gravity Scale: 0
   - Constraints: Freeze Rotation Z
   - Collision Detection: Continuous (consigliato)
   - Interpolate: Interpolate
4. Aggiungi un Collider2D (CapsuleCollider2D o CircleCollider2D).
5. Aggiungi `CoopPlayerController`, imposta Player Number = 1 e Move Speed = 4.5.
6. Duplica l'oggetto, rinominalo `Player 2` e imposta Player Number = 2.
7. Posiziona i due giocatori in punti diversi dell'arena.

## Collisioni tra i giocatori

1. In Inspector seleziona Layer > Add Layer.
2. Crea il layer `Player`.
3. Assegna entrambi i personaggi al layer Player.
4. Apri Edit > Project Settings > Physics 2D.
5. Nella matrice Layer Collision Matrix deseleziona l'intersezione Player / Player.

I collider continueranno a interagire con muri e ostacoli appartenenti agli altri layer.
