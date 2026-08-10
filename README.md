# Jimmy

[![Itch.io](https://img.shields.io/badge/Play%20on-Itch.io-red?style=for-the-badge&logo=itch.io)](https://redfieldnicholas.itch.io/jimmy)
[![YouTube](https://img.shields.io/badge/Watch-Gameplay-red?style=for-the-badge&logo=youtube)](https://youtu.be/ZGNJpjHr41M)

> **Jimmy** is a short, atmospheric clicker built with **Unity**.

---

## About the Project

Jimmy just moved into a small apartment. The room is empty, the only light
comes from a bare bulb on the ceiling, and the view outside isn't much better.

Click on Jimmy — he'll blink back. Keep clicking, and the room slowly stops
being empty: a bed, a lamp, a wardrobe, a nightstand, until finally there's
something on the wall worth looking at.

No dialogue, no currency, no story to read — just a room filling up, one
click at a time. A short, quiet, single-sitting experience (~100 clicks,
5–10 minutes).

This repository contains the full Unity source code: scripts, scenes, and assets.

---

## Screenshots

<p align="center">
  <img src="https://img.itch.zone/aW1hZ2UvNDg4MTE4Mi8yOTE3MTA5Ni5wbmc=/original/KRHsfe.png" width="30%" alt="Jimmy's empty room at the start">
  <img src="https://img.itch.zone/aW1hZ2UvNDg4MTE4Mi8yOTE3MTEyNS5wbmc=/original/qpCwAk.png" width="30%" alt="Jimmy's room partway furnished">
  <img src="https://img.itch.zone/aW1hZ2UvNDg4MTE4Mi8yOTE3MTAzOS5wbmc=/original/mKSCi5.png" width="30%" alt="The ending screen">
</p>

---

## Features

- Click on Jimmy to make progress — he blinks back at you
- No monetary currency, no upgrade shop — just click and see what happens
- Room fills up gradually as you reach click milestones (10 / 20 / 40 / 60 / 80 / 100)
- Sound cues on every new item appearing in the room
- A single visual payoff at the end that ties back to a piece of decor you
  unlock along the way
- ~100 clicks from empty room to home

---

## How to Play

You can play the compiled version directly in your browser, or download the
build, on **Itch.io**:

**[Play Jimmy on Itch.io](https://redfieldnicholas.itch.io/jimmy)**

---

## Gameplay & Trailer

Check out the gameplay preview on YouTube:

**[Watch on YouTube](https://youtu.be/ZGNJpjHr41M)**

---

## Tech Stack

- **Engine:** Unity 2019.4 LTS (2019.4.41f2)
- **Language:** C#
- **Platforms:** WebGL / Windows
- **UI:** Unity UI (uGUI) + TextMeshPro

---

## How to Run the Source Code

1. Clone the repository:
   ```
   git clone https://github.com/redfieldnicholas/Jimmy.git
   ```
2. Open **Unity Hub** and choose **Add project from disk**, then select the
   cloned folder.
3. Make sure you have **Unity 2019.4 LTS (2019.4.41f2)** installed — the
   project was built and tested on this exact version. Unity Hub will offer
   to install it automatically if it's missing.
4. Once the project opens, go to `Assets/Scenes`, open the main scene, and
   press **Play**.

---

## Project Structure

```
Assets/
  Scenes/         # Main game scene
  Scripts/        # Gameplay logic (click handling, room progression)
  Sprites/        # Jimmy, room background, furniture, UI art
ProjectSettings/  # Unity project configuration
Packages/         # Unity package manifest
```

---

## Credits

Made solo by [Nicholas Redfield](https://redfieldnicholas.itch.io) — art,
code, and sound design.

---

## License

No license has been added yet — all rights reserved by default. If you'd
like to reuse or build on this project, please reach out first.
