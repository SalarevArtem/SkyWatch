# SkyWatch — Погодное приложение WPF

Desktop-приложение для просмотра погоды, реализованное на **C# / WPF / .NET 8** с паттерном **MVVM**.

## Где взять токен для погоды?

Это приложение использует **Open-Meteo** — полностью **бесплатный API без регистрации и токена**.

Если ты хочешь переключиться на **OpenWeatherMap** (с токеном):
1. Зарегистрируйся на https://openweathermap.org/
2. Перейди в **My API Keys** в личном кабинете
3. Скопируй ключ (бесплатный тариф — 1000 запросов/день)
4. В `Services/WeatherService.cs` замени URL на:
   ```
   https://api.openweathermap.org/data/2.5/weather?q={city}&appid=ВАШ_КЛЮЧ&units=metric&lang=ru
   ```

## Запуск

### Требования
- .NET 8 SDK (https://dotnet.microsoft.com/download)
- Windows (WPF — только Windows)
- Visual Studio 2022 или JetBrains Rider

### В Visual Studio
1. Открыть `SkyWatch.csproj`
2. Нажать **F5**

### Через терминал
```bash
dotnet restore
dotnet run
```

## Структура проекта

```
SkyWatch/
├── Commands/
│   └── RelayCommand.cs          — ICommand реализация
├── Converters/
│   └── Converters.cs            — IValueConverter'ы
├── Models/
│   ├── WeatherDtos.cs           — DTO для JSON
│   ├── WeatherModels.cs         — Модели для UI
│   └── WeatherCodeMapper.cs     — Коды WMO → описание + эмодзи
├── Services/
│   └── WeatherService.cs        — HTTP + десериализация
├── ViewModels/
│   ├── ViewModelBase.cs         — INotifyPropertyChanged
│   └── MainViewModel.cs         — Команды, состояние, таймер
├── Views/
│   ├── MainWindow.xaml          — UI
│   └── MainWindow.xaml.cs       — Code-behind (пустой, MVVM!)
├── App.xaml                     — Глобальные стили, тёмная тема
└── SkyWatch.csproj
```

## Функциональность

- Поиск города с геокодингом
- Добавление нескольких городов (чипы с удалением)
- Текущая погода: температура, ощущаемая, влажность, ветер, давление
- Почасовой график температуры (24 ч) — LiveCharts2
- Прогноз на 7 дней
- Автообновление каждые 10 минут
- Тёмная тема
