# 💧 HydrationHint v2

A simple WPF desktop app to remind you to stay hydrated, featuring:

- 🌸 Animated water droplet reminders
- 🌧️ Multiple animation styles (Droplet, Rain, Wave)
- ⏱️ Customizable reminder intervals (1 min, 30 min, 1 hr)
- 🎛️ Setup window to control animation + timing
- 🔍 Non-intrusive overlay UI that pops up in the corner

---

## 🔧 Features

| Feature             | Description                                      |
|---------------------|--------------------------------------------------|
| 💦 Droplet Animation | A blue water droplet fades in and out           |
| 🌧️ Rain (Planned)    | Multiple droplets falling (coming soon)         |
| 🌊 Wave (Planned)    | Gentle sweep effect across screen (coming soon) |
| 🕒 Interval Choice   | Choose how often you get reminded                |
| ✅ Start/Stop Button | Control the animation manually                   |

---

## 🛠 How to Build

1. Open `HydrationHint.sln` in Visual Studio
2. Build the project (`Ctrl+Shift+B`)
3. Run the app (`F5`)
4. The **Setup Window** will launch first
5. Choose animation style + interval, then click **Start**

---

## 🚫 .gitignore Included

This repo uses a `.gitignore` to exclude:
- `bin/`, `obj/`, `.vs/`, `.user` files
- Temporary build artifacts
- Machine-specific settings

---

## 📅 Changelog

**v2**
- Added SetupWindow for user input
- Accepts animation type and interval
- Converted droplet from pink circle to actual teardrop shape
- Implemented dispatcher timers for custom intervals

---

## 📦 Planned Features

- [ ] Implement real Rain and Wave animations
- [ ] Add tray icon support
- [ ] Add sound or toast notifications
- [ ] Track hydration history and stats

---

## 🧃 Stay hydrated.
