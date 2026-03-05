# Country Explorer

Кроссплатформенное приложение на **.NET MAUI** для просмотра информации о странах мира. Данные загружаются через REST API [RestCountries](https://restcountries.com), избранные страны сохраняются локально в **SQLite**.

---

## Требования

- .NET 10 SDK
- workload: `dotnet workload install maui`
- Windows 10/11 (для запуска на Windows), Android, iOS или macOS (Mac Catalyst) по желанию

---

## Запуск

```bash
cd MauiApp_Project
dotnet build -f net10.0-windows10.0.19041.0
dotnet run -f net10.0-windows10.0.19041.0
```

Либо откройте решение в Visual Studio 2022 и запустите проект, выбрав нужную платформу (Windows Machine, Android Emulator и т.д.).

---

## Архитектура

- **MVVM**: экраны привязаны к ViewModel через `BindingContext`, команды — `RelayCommand`, свойства — `ObservableProperty` (CommunityToolkit.Mvvm).
- **Слои**:
  - **Models** — `Country` (API), `FavoriteCountry` (SQLite).
  - **Services** — `ICountryApiService` (REST), `IFavoritesRepository` (SQLite), `IConnectivityService`, `IPreferencesService`.
  - **ViewModels** — логика экранов, без прямых ссылок на UI.
  - **Views** — XAML-страницы и привязки.

---

## Экраны (4+)

| Экран        | Описание |
|-------------|----------|
| **Страны**  | Список всех стран из API, поиск по названию/региону, переход к детали по нажатию. |
| **Деталь страны** | Флаг, название, население, регион, столица, языки, кнопка «В избранное» / «Удалить из избранного». |
| **Избранное** | Список сохранённых в SQLite стран; свайп — удаление, нажатие — переход к детали. |
| **Настройки** | Тёмная тема (Preferences), уведомления, версия приложения. |

---

## Реализованные требования

- Не менее **4 экранов** — Страны, Деталь страны, Избранное, Настройки.
- **MVVM** с привязками (Binding, Command, ObservableProperty).
- **Локальное хранение** — SQLite (таблица избранных стран).
- **Сеть** — REST API RestCountries (GET all, GET by alpha code).
- **Платформенные возможности** — **Connectivity** (проверка сети), **Preferences** (настройки темы и уведомлений).
- Код разбит по папкам (Models, Services, ViewModels, Views, Converters), основные типы и методы снабжены комментариями.

---

## Скриншоты

1. **Главный экран — список стран**  
<img width="1878" height="744" alt="image" src="https://github.com/user-attachments/assets/3d1f94f0-9eda-4117-9a45-72d6fcf3a5a7" />

2. **Деталь страны**  
<img width="1890" height="643" alt="image" src="https://github.com/user-attachments/assets/4d66089e-9b4b-4e6d-923a-e5199f435fa3" />

3. **Избранное**  
<img width="1856" height="346" alt="image" src="https://github.com/user-attachments/assets/77f9ed7a-2d1e-4fa4-aaba-319adc460afe" />
<img width="1893" height="658" alt="image" src="https://github.com/user-attachments/assets/38d8ed97-40ae-4dcc-88b0-4b4f4db56668" />


4. **Настройки**  
<img width="1907" height="752" alt="image" src="https://github.com/user-attachments/assets/e738fcd4-03ee-4b9e-92e8-e2b0d76fbdc7" />


