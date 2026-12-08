# Arkanoid – Joviat 26/27

Pràctica de Arkanoid, ARAM ROC

- **Unity:** 6000.3.25f1 (Universal 2D)
- **Escenes:** `Assets/Scenes/MainMenu.unity` (escena inicial) i `Assets/Scenes/GameScene.unity`
- **Vídeo de demostració:** _(afegir l'enllaç de YouTube)_

> Per jugar des de l'editor, obre `MainMenu` i prem Play. Si l'escena `MainMenu` no existeix,
> l'script d'editor `MainMenuSceneBuilder` la crea automàticament en compilar
> (també es pot fer des del menú **Arkanoid > Crear escena MainMenu**), i la posa la primera al Build Profiles.

## Controls

A, D, Fletxa dreta i esquerra: MOURE LA PALA
Space: LLENÇAR LA PILOTA
Space, Enter: CONTINUAR DE NIVELL (Al acabar el nivell)


## Puntuació

Les regles són al script "ScoreRules":

Exemples de la puntuació: al nivell 1 un brick d'1 impacte dona 50 punts i un de 3 impactes 150 (+10 +10 dels dos impactes previs);
al nivell 3 el mateix brick de 3 impactes dona 450.
Un brick destruït per la pilota perforant dona els punts de destrucció complets (sense punts d'impacte).
Cada brick només pot puntuar la seva destrucció una vegada (`Brick.broken`), encara que dues pilotes el toquin en el mateix frame.



## Bricks


Quan un brick resistent rep un impacte, el color s'enfosqueix;

## Power-ups

Quan es destrueix un brick hi ha un **20 %** de probabilitat que caigui un power-up (pesos: multibola 3, vida 1, pala 3, perforant 3).
Es recullen tocant-los amb la pala; si cauen a la DeathZone desapareixen sense aplicar l'efecte.


## Nivells i dificultat

- En destruir tots els bricks apareix el panell **Nivell superat** amb el bonus; amb el botó o `Espai` es passa al següent.
- Es conserven punts i vides entre nivells (`GameSession`).
- La dificultat augmenta a cada nivell:
  - **Més bricks:** 4 files al nivell 1, una més per nivell, fins a 7 (9 columnes).
  - **Més resistents:** probabilitat de bricks de 2 impactes = 15 % + 8 % per nivell; de 3 impactes = 8 % per nivell a partir del nivell 2 (cada tipus amb un màxim del 40 %). Les files superiors tenen més probabilitat de ser resistents.
  - La pilota va una mica més ràpida.
- Quan s'acaba el nivell o la partida s'aturen totes les pilotes, s'eliminen les pilotes extra i els power-ups que estaven caient.
- Sense vides: panell **Game Over** amb la puntuació i el rècord, i botó **Menú** per tornar al menú principal.

## Sons

Els efectes es generen per codi a "AudioManager" (ones quadrada/triangular/soroll, estil arcade) amb volums equilibrats:
rebot amb la pala, rebot a les parets, impacte en brick, brick destruït, llançament, power-up, vida extra, vida perduda,
nivell superat, game over i clic de botó. Per fer servir un so propi, posa un clip a `Assets/Resources/Sounds/` amb el nom del so
(p. ex. `BrickBreak.wav`) i substituirà el generat.

