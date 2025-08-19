Unity 2D Match-3 Puzzle — Android Release w/ Firebase Leaderboard

Overview

This repository contains a Unity 2022.3 (LTS) 2D Match-3 puzzle game scaffold targeting Android (min SDK 21), IL2CPP, ARMv7 + ARM64, .NET Standard 2.1, portrait orientation. It includes a functional core board engine (swap, match, cascades, refill, shuffle), scoring, simple boosters, and Firebase service stubs (Auth, Remote Config, Analytics, Leaderboard via Cloud Function). UI and content are minimal and intended as a starting point.

What’s Included

- Core board logic: swap validation, match detection (3+), cascades, gravity, refill, shuffle on dead-end.
- Powerups: simple Line and Bomb creation from 4-in-a-row and L/T shapes (basic triggering).
- Procedural level generator and `LevelDefinition` config ScriptableObjects.
- Services: Save, Audio, Haptics, Firebase (stubbed if SDK not installed), Leaderboard client.
- UI stubs: Menu, Game HUD, Leaderboard, Settings.
- Firebase Cloud Functions example for secure score submission and Firestore layout.
- Remote Config defaults JSON.

What You Need To Add

- Sprites, audio, particles, and polished UI.
- Scenes: create `Boot`, `Menu`, `Game`, `Leaderboard` scenes and wire the UI presenters.
- Firebase Unity SDK (App, Auth, Functions, Firestore/Realtime DB, RemoteConfig, Analytics) via UPM or .unitypackages.

Project Structure

- `Assets/Scripts/Board` — Board mechanics and tile logic
- `Assets/Scripts/Systems` — Game loop, level generator, boosters
- `Assets/Scripts/Services` — Save, Audio, Haptics, Firebase, Leaderboard
- `Assets/Scripts/UI` — UI presenters
- `Assets/Scripts/Config` — ScriptableObject definitions
- `Assets/Resources/Configs` — Defaults (Remote Config)
- `cloud-functions/functions` — Firebase Cloud Functions code

Unity Version

- Unity 2022.3.51f1 (LTS)

Setup

1) Open the project in Unity

- Create a new empty Unity 3D (URP/Builtin) project in Unity Hub using 2022.3 LTS.
- Close the editor and copy the `Assets`, `Packages` (if present), and `ProjectSettings` (if present) directories from your new project into this repository root OR copy this repository contents into the Unity project root. Alternatively, add this folder to an existing Unity project and place `Assets` under the project root.

2) Scenes and Build Settings

- Create scenes: `Boot`, `Menu`, `Game`, `Leaderboard`.
- Add them to Build Settings in this order.
- In `Boot`, add an empty `GameObject` with `FirebaseService` (optional) and a bootstrapping script that loads Remote Config then `Menu` (you can add a simple loader or do it in `FirebaseService` OnInitialized callback).

3) UI

- Use Canvas Scaler: Scale With Screen Size, Reference 1080×1920, Match = 0.5.
- Hook `MenuUI`, `GameHUD`, `LeaderboardUI`, `SettingsUI` to your UI GameObjects.

4) Android Player Settings

- Scripting Backend: IL2CPP, Architectures: ARMv7 + ARM64, Min API: 21.
- Orientation: Portrait, Disable auto-rotate to landscape.

5) Firebase SDK (optional but recommended)

- Install Firebase Unity SDK via UPM or .unitypackages: App, Auth, Functions, Firestore (or Realtime DB), RemoteConfig, Analytics.
- Define the scripting symbol `FIREBASE_SDK` in Player Settings to enable Firebase code paths.
- Put your `google-services.json` in `Assets/` and run the official Firebase setup steps.

6) Cloud Functions

- Deploy the functions under `cloud-functions/functions` to your Firebase project.
- Update Security Rules and ensure Firestore is in production mode if needed.

7) Remote Config

- Import `Assets/Resources/Configs/remote_config_defaults.json` into Firebase Remote Config as defaults, or load as a TextAsset and parse.

8) Input and Haptics

- Basic touch input is handled in the board controller; haptics use `Handheld.Vibrate` (Android). You can integrate more advanced haptics as needed.

Notes

- Code compiles without Firebase if `FIREBASE_SDK` is not defined; Firebase classes are stubbed.
- This is a starting point intended for extension and polish.

License

MIT

<h1 align="center">Hi 👋, I'm Srinivasan R</h1>
<h3 align="center">A passionate Unity3D developer from India</h3>

<p align="left"> <img src="https://komarev.com/ghpvc/?username=rsrinivasan-vcet&label=Profile%20views&color=0e75b6&style=flat" alt="rsrinivasan-vcet" /> </p>

- 🌱 I’m currently learning **AR/VR**

- 👨‍💻 All of my projects are available at [https://github.com/RSrinivasan-vcet](https://github.com/RSrinivasan-vcet)

- 💬 Ask me about **Unity3D, C#, Java**

- 📫 How to reach me **r.srinivasan.vcet@gmail.com**


<h3 align="left">Languages and Tools:</h3>
<p align="left"> <a href="https://developer.android.com" target="_blank"> <img src="https://raw.githubusercontent.com/devicons/devicon/master/icons/android/android-original-wordmark.svg" alt="android" width="40" height="40"/> </a> <a href="https://www.blender.org/" target="_blank"> <img src="https://download.blender.org/branding/community/blender_community_badge_white.svg" alt="blender" width="40" height="40"/> </a> <a href="https://www.cprogramming.com/" target="_blank"> <img src="https://raw.githubusercontent.com/devicons/devicon/master/icons/c/c-original.svg" alt="c" width="40" height="40"/> </a> <a href="https://www.w3schools.com/cpp/" target="_blank"> <img src="https://raw.githubusercontent.com/devicons/devicon/master/icons/cplusplus/cplusplus-original.svg" alt="cplusplus" width="40" height="40"/> </a> <a href="https://www.w3schools.com/cs/" target="_blank"> <img src="https://raw.githubusercontent.com/devicons/devicon/master/icons/csharp/csharp-original.svg" alt="csharp" width="40" height="40"/> </a> <a href="https://dotnet.microsoft.com/" target="_blank"> <img src="https://raw.githubusercontent.com/devicons/devicon/master/icons/dot-net/dot-net-original-wordmark.svg" alt="dotnet" width="40" height="40"/> </a> <a href="https://expressjs.com" target="_blank"> <img src="https://raw.githubusercontent.com/devicons/devicon/master/icons/express/express-original-wordmark.svg" alt="express" width="40" height="40"/> </a> <a href="https://firebase.google.com/" target="_blank"> <img src="https://www.vectorlogo.zone/logos/firebase/firebase-icon.svg" alt="firebase" width="40" height="40"/> </a> <a href="https://git-scm.com/" target="_blank"> <img src="https://www.vectorlogo.zone/logos/git-scm/git-scm-icon.svg" alt="git" width="40" height="40"/> </a> <a href="https://www.java.com" target="_blank"> <img src="https://raw.githubusercontent.com/devicons/devicon/master/icons/java/java-original.svg" alt="java" width="40" height="40"/> </a> <a href="https://www.linux.org/" target="_blank"> <img src="https://raw.githubusercontent.com/devicons/devicon/master/icons/linux/linux-original.svg" alt="linux" width="40" height="40"/> </a> <a href="https://www.mongodb.com/" target="_blank"> <img src="https://raw.githubusercontent.com/devicons/devicon/master/icons/mongodb/mongodb-original-wordmark.svg" alt="mongodb" width="40" height="40"/> </a> <a href="https://www.mysql.com/" target="_blank"> <img src="https://raw.githubusercontent.com/devicons/devicon/master/icons/mysql/mysql-original-wordmark.svg" alt="mysql" width="40" height="40"/> </a> <a href="https://nodejs.org" target="_blank"> <img src="https://raw.githubusercontent.com/devicons/devicon/master/icons/nodejs/nodejs-original-wordmark.svg" alt="nodejs" width="40" height="40"/> </a> <a href="https://developer.apple.com/library/archive/documentation/Cocoa/Conceptual/ProgrammingWithObjectiveC/Introduction/Introduction.html" target="_blank"> <img src="https://www.vectorlogo.zone/logos/apple_objectivec/apple_objectivec-icon.svg" alt="objectivec" width="40" height="40"/> </a> <a href="https://opencv.org/" target="_blank"> <img src="https://www.vectorlogo.zone/logos/opencv/opencv-icon.svg" alt="opencv" width="40" height="40"/> </a> <a href="https://www.oracle.com/" target="_blank"> <img src="https://raw.githubusercontent.com/devicons/devicon/master/icons/oracle/oracle-original.svg" alt="oracle" width="40" height="40"/> </a> <a href="https://www.photoshop.com/en" target="_blank"> <img src="https://raw.githubusercontent.com/devicons/devicon/master/icons/photoshop/photoshop-line.svg" alt="photoshop" width="40" height="40"/> </a> <a href="https://www.sqlite.org/" target="_blank"> <img src="https://www.vectorlogo.zone/logos/sqlite/sqlite-icon.svg" alt="sqlite" width="40" height="40"/> </a> <a href="https://www.tensorflow.org" target="_blank"> <img src="https://www.vectorlogo.zone/logos/tensorflow/tensorflow-icon.svg" alt="tensorflow" width="40" height="40"/> </a> <a href="https://unity.com/" target="_blank"> <img src="https://www.vectorlogo.zone/logos/unity3d/unity3d-icon.svg" alt="unity" width="40" height="40"/> </a> </p>

<p><img align="left" src="https://github-readme-stats.vercel.app/api/top-langs?username=rsrinivasan-vcet&show_icons=true&locale=en&layout=compact" alt="rsrinivasan-vcet" /></p>

<p>&nbsp;<img align="center" src="https://github-readme-stats.vercel.app/api?username=rsrinivasan-vcet&show_icons=true&locale=en" alt="rsrinivasan-vcet" /></p>
