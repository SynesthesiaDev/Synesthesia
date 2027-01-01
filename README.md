# 🧪 Synesthesia

![GitHub Workflow Status](https://img.shields.io/github/actions/workflow/status/SynesthesiaDev/Synesthesia/nuget.yml?branch=main&style=for-the-badge&label=Build&color=33cc33)
![NuGet Version](https://img.shields.io/nuget/v/Synesthesia.Engine?style=for-the-badge&color=blue&label=Release)

![Target .NET](https://img.shields.io/badge/.NET-10.0-512bd4?style=for-the-badge&logo=dotnet)
![License](https://img.shields.io/badge/License-MIT-black?style=for-the-badge)

A code-first game engine for C#, built with SDL3 and OpenGL

```csharp
var game = new GameBuilder()
    .SetWindowName("My first game!")
    .SetWindowHost(new SDL3WindowHost())
    .Build();

game.OnInitialized.Subscribe(_ =>
{
    game.DrawableScene2D.Children =
    [
        new Text2D
        {
            Text = "Hello, Synesthesia!",
            Anchor = Anchor.Centre,
            Origin = Anchor.Centre,
        }
    ];
});

game.Run();
```

More examples in project `Synesthesia.Demo`

---

## ⚡ Built in

- **OpenTabletDriver** (low-latency tablet input)
- **Discord Social SDK** (presence, ask to join, spectating)
- **WASAPI Support** (realtime audio on Windows)

---

## 🧩 Included Components

Buttons, textboxes, sliders, progress bars, scrollable containers,
blur and buffered containers, parallax, and localization support.
Browse them all in `Synesthesia.Demo`

---

## ✅ Status

| Platform        | State                    |
|-----------------|--------------------------|
| Windows         | ✅ Tested                |
| Linux (Wayland) | ✅ Tested                |
| Linux (X11)     | ⚠️ Untested              |
| MacOS           | ⚠️ Untested              |
| Android         | 🧪 Planned               |
| iOS             | ❌ Not currently planned |

---

## 💻 Building

```shell
git clone https://github.com/SynesthesiaDev/Synesthesia.git
dotnet run --project Synesthesia.Demo
```

---

## ❓ Why?

I was personally annoyed by constantly fighting property inspectors and trying to find stuff in game engine UIs, as well
as either pretty weak C# bindings in engines like Godot or just generally all the engine components not being written in
C#. I find code-first engine like this allows for rapid iteration and increased productivity at the cost of being less
beginner-friendly.

---

## ❤️ Contributing

Bug reports and PRs are welcome

I firmly believe in human contributions. Any contribution, be it an issue report or a pull request, which is created by,
documented by, or aided by AI/LLM usage will be closed and locked without further discussion.

---

## 📋 License

This engine is licensed under [MIT License](https://opensource.org/license/MIT). Please note that the [BASS](https://www.un4seen.com/) audio library (dependency of this engine) is a commercial product. While it is free for non-commercial use, please ensure to obtain a valid license if you plan on distributing any application using it commercially.