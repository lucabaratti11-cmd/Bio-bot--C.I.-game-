# Bio-bot — Piano di sviluppo

> Documento operativo del progetto. Aggiornare questo file quando un obiettivo viene completato e verificato in Unity. Un modulo è **completato** solo quando il codice è integrato, configurato nella scena e testato; il solo caricamento su GitHub non basta.

## Stato generale

- **Progresso:** fase iniziale
- **Target:** Unity 2D, C#, co-op locale per 2 giocatori sullo stesso PC
- **Durata prevista:** circa 5 minuti per livello
- **Priorità:** costruire moduli piccoli, indipendenti e testabili, senza scrivere tutto il gioco in una volta.

### Legenda
- [ ] Da fare
- [~] In corso / implementato ma non ancora verificato
- [x] Completato e testato in Unity

## 0. Fondamenta del progetto

- [ ] Verificare versione Unity, template 2D e impostazioni del progetto.
- [ ] Definire struttura cartelle: Scripts, Prefabs, Scenes, ScriptableObjects, Art, Audio, UI.
- [ ] Impostare scena di test e convenzioni per layer, sorting layer e tag.
- [ ] Verificare GitHub ↔ Unity: pull, commit e push senza perdere modifiche locali.

**Criterio di completamento:** progetto ordinato, scena di test avviabile e sincronizzazione Git funzionante.

## 1. Movimento, input co-op e telecamera

- [~] Script movimento riutilizzabile per entrambi i giocatori: `PlayerMovement2D.cs` (caricato su GitHub, da verificare in Unity).
- [~] Telecamera che segue il punto medio e regola lo zoom: `DynamicCamera2D.cs` (caricato su GitHub, da verificare in Unity).
- [ ] Configurare Player 1: WASD; Player 2: frecce direzionali.
- [ ] Aggiungere supporto a due gamepad.
- [ ] Impedire le collisioni fisiche tra i due giocatori.
- [ ] Verificare che entrambi restino nell'inquadratura e nei limiti dell'arena.

**Criterio di completamento:** due giocatori si muovono contemporaneamente da tastiera e gamepad; non si bloccano tra loro e la camera li inquadra correttamente.

## 2. Architettura giocatori e classi

- [ ] Creare prefab base del giocatore e componenti modulari.
- [ ] Definire dati delle classi tramite ScriptableObjects.
- [ ] Implementare selezione delle classi per i due giocatori.
- [ ] Implementare statistiche e ruoli:
  - Tank: 250 HP, danno base 30, velocità 3.5.
  - Assassin: 150 HP, danno base 18, velocità 5.5.
  - Healer: 160 HP, danno base 12, velocità 4.5.
  - Stregone: 140 HP, danno base 22, velocità 4.5.
- [ ] Verificare che statistiche e abilità siano configurabili senza duplicare gli script.

**Criterio di completamento:** i due giocatori possono scegliere classi diverse e ricevono i valori corretti.

## 3. Combattimento e abilità

- [ ] Sistema danni, hitbox, invulnerabilità breve e knockback.
- [ ] Attacco base e attacco caricato.
- [ ] Skill speciale e skill caricata.
- [ ] Abilità specifiche del Tank.
- [ ] Combo e mobilità dell'Assassin.
- [ ] Santuario, cura e scudo dell'Healer.
- [ ] Fuoco, ghiaccio e Frenesia Elementale dello Stregone.
- [ ] Effetti visivi e feedback per colpi, caricamenti e abilità.

**Criterio di completamento:** ogni classe dispone di attacco base, attacco caricato, skill e skill caricata funzionanti e distinguibili.

## 4. Sistemi co-op condivisi

- [ ] Teletrasporto: scambio istantaneo di posizione tra i giocatori.
- [ ] Cooldown teletrasporto di 7–8 secondi.
- [ ] Overheat: barra da 100 unità, costi delle azioni e raffreddamento passivo.
- [ ] Blocco di skill e teletrasporto per 6 secondi al raggiungimento dell'overheat.
- [ ] Feedback visivo e sonoro dell'overheat.
- [ ] Sistema HP e stato a terra a 0 HP.
- [ ] Revive: compagno vicino per 4 secondi; ritorno al 30% degli HP.
- [ ] Game Over solo quando entrambi i giocatori sono a terra.
- [ ] Token cura: spawn ogni 15 secondi, massimo 4 presenti.
- [ ] Shared Heal: entrambi ricevono il 50% del valore del token raccolto.

**Criterio di completamento:** tutti i sistemi condivisi funzionano in una scena di test con due giocatori e rispettano tempi e valori specificati.

## 5. Nemici comuni e infrastruttura delle arene

- [ ] Sistema riutilizzabile per HP, danni, movimento, attacchi e morte dei nemici.
- [ ] AI nemici e gestione dei bersagli.
- [ ] Prefab nemico base.
- [ ] Nemico a distanza.
- [ ] Nemici volanti e Phantom.
- [ ] Nemico Tank elite.
- [ ] Stregone elite.
- [ ] Spawn manager configurabile.
- [ ] Arena, muri, limiti e punti di spawn.

**Criterio di completamento:** tutti i tipi di nemico possono essere creati dai prefab, attaccano secondo il ruolo previsto e possono essere sconfitti.

## 6. Livello 1 — Boss «Prototipo Corrotto»

- [ ] Arena e configurazione del timer da 5 minuti.
- [ ] Boss con 850 HP e dimensioni previste.
- [ ] Fase 1: forma cespuglio e debolezza al fuoco.
- [ ] Fase 2: forma robot, debolezza fisica e aumento danni.
- [ ] Enrage sotto 50 HP.
- [ ] Attacchi Slam, Rotolata e Salto con preavvisi leggibili.
- [ ] Barra vita boss, vittoria, sconfitta e transizione.

**Criterio di completamento:** il boss è affrontabile in co-op, cambia fase correttamente e il livello termina in modo coerente.

## 7. Livello 2 — Boss «Rampicante Maledetto»

- [ ] Arena e boss statico con spostamenti sotterranei.
- [ ] Attacco di contatto.
- [ ] Radici dal basso con indicatore di pericolo.
- [ ] Frustata dall'alto.
- [ ] Fase piattaforme sotto il 20% HP.
- [ ] Acido, piattaforme sicure e danni da caduta.
- [ ] Barra vita, timer e condizioni di fine livello.

**Criterio di completamento:** attacchi e piattaforme sono leggibili e il livello è completabile in co-op.

## 8. Livello 3 — Raid sopravvivenza

- [ ] Arena e spawn dai lati opposti.
- [ ] Timer totale di 300 secondi.
- [ ] Configurare le 10 ondate e la progressione temporale.
- [ ] Integrare tutte le tipologie di nemici.
- [ ] Mini-boss e assalto finale.
- [ ] Verificare prestazioni e quantità massima di nemici simultanei.
- [ ] Schermata di risultato al termine dei 5 minuti.

**Criterio di completamento:** le 10 ondate si susseguono nei tempi previsti e la modalità termina correttamente dopo 300 secondi.

## 9. Livello 4 — Tower Defense «Difesa del Cuore»

- [ ] Cristallo/Cuore con 500 HP.
- [ ] Tre ondate da 90 secondi.
- [ ] Nemici diretti verso il Cristallo, ignorando i giocatori come bersagli primari.
- [ ] Danno nel tempo dei nemici normali al Cristallo.
- [ ] Attacco esplosivo dei Tank.
- [ ] Barra vita del Cristallo e condizioni di vittoria/sconfitta.

**Criterio di completamento:** i giocatori possono difendere il Cuore per tutte le ondate e il risultato dipende dai suoi HP residui.

## 10. UI, menu e flusso di gioco

- [ ] HUD Player 1 e Player 2: HP, overheat e cooldown TP.
- [ ] Timer centrale e barra boss/Cristallo contestuale.
- [ ] Indicatori di revive, stato a terra e avvisi di pericolo.
- [ ] Schermata iniziale e selezione classi.
- [ ] Avvio partita, passaggio tra livelli e schermata risultati.
- [ ] Pausa e riavvio.
- [ ] UI leggibile a distanza su schermi usati negli eventi pubblici.

**Criterio di completamento:** una partita può essere avviata, giocata e conclusa senza interventi dall'Editor.

## 11. Audio, grafica e rifinitura

- [ ] Effetti sonori per attacchi, danni, cure, revive, TP e overheat.
- [ ] Musiche e variazioni per boss/ondate.
- [ ] Animazioni e telegraph degli attacchi.
- [ ] Effetti particellari e feedback visivi.
- [ ] Rifinitura di leggibilità, bilanciamento e accessibilità.

**Criterio di completamento:** tutte le azioni importanti hanno feedback chiari e coerenti.

## 12. Test, bilanciamento e build evento

- [ ] Test completo con due giocatori reali.
- [ ] Test di ogni classe e combinazione di classi.
- [ ] Test di revive, game over, cure e overheat.
- [ ] Test dei quattro livelli e dei relativi timer.
- [ ] Bilanciamento di HP, danni, spawn e difficoltà.
- [ ] Test su PC e schermo previsti per l'associazione.
- [ ] Controllo prestazioni, risoluzione, input e stabilità.
- [ ] Creare build finale e verificare avvio senza Unity Editor.
- [ ] Preparare una procedura rapida per avviare e resettare la partita durante gli eventi.

**Criterio di completamento:** build stabile, testata e pronta per essere usata a un evento pubblico.

---

## Registro dei completamenti

| Data | Obiettivo completato | Verifica effettuata | Note |
|---|---|---|---|
| 2026-12-14 | Creato il piano di sviluppo | Specifiche iniziali trascritte dal documento di progetto | Movimento e camera risultano già caricati su GitHub, ma restano da verificare in Unity |

## Regola di aggiornamento

Quando completiamo un obiettivo:
1. Verifichiamo insieme il risultato in Unity.
2. Cambiamo la relativa casella da `[ ]` o `[~]` a `[x]`.
3. Aggiungiamo una riga al Registro dei completamenti con data e test effettuato.
4. Salviamo la modifica in questo file e la carichiamo su GitHub con un commit dedicato.

**Nota:** questo aggiornamento non avviene in automatico mentre non stiamo lavorando in chat. Quando mi comunichi che un obiettivo è stato completato, aggiornerò il documento e lo salverò nella repository.
