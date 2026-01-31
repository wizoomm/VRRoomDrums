# VR Room Drums

VR-приложение для игры на виртуальных барабанах в Unity с поддержкой XR (Oculus, OpenXR).

## Демо

![Демо проекта](video/1.gif)

**[Полное видео (2.mov)](video/2.mov)**

## Описание

VR Room Drums — это комната в виртуальной реальности, где можно играть на барабанах с помощью VR-контроллеров. В проекте используются XR Interaction Toolkit, поддержка Oculus и OpenXR.

### Возможности

- Игра на виртуальных барабанах в VR
- Звуковая отдача при ударе палочками
- UI с названием воспроизводимой композиции
- Готовые сцены и 3D-модели (барабанные палочки, гитара, постеры)

## Требования

- **Unity** 6.x (совместимо с URP 17.x)
- **XR**: Oculus / OpenXR
- VR-шлем и контроллеры

## Установка и запуск

1. Клонируйте репозиторий:
   ```bash
   git clone https://github.com/wizoomm/VRRoomDrums.git
   ```
2. Откройте проект в Unity Hub.
3. Откройте сцену `Assets/Scenes/VRRoom.unity`.
4. Подключите VR-устройство и нажмите Play.

## Структура проекта

- `Assets/Scenes/` — сцены (VRRoom)
- `Assets/Scripts/` — скрипты (DrumPad, PosterMusicUI и др.)
- `Assets/Audio/` — звуки и музыка
- `Assets/Models/`, `Assets/Drumstick/` — 3D-модели
- `video/` — демо-видео и GIF

## Технологии

- Unity 6, Universal Render Pipeline
- XR Interaction Toolkit 3.x
- XR Hands, Oculus XR, OpenXR
