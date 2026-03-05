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

После запуска приложения сделайте снимки экрана и поместите их в папку `docs/screenshots` (или замените ссылки ниже на свои файлы).

1. **Главный экран — список стран**  
   ![Список стран](docs/screenshots/01-countries.png)  
   *Загрузка списка стран, поиск, отображение флага, названия, региона и населения.*

2. **Деталь страны**  
   ![Деталь страны](docs/screenshots/02-detail.png)  
   *Флаг, название, население, регион, столица, языки и кнопка избранного.*

3. **Избранное**  
   ![Избранное](docs/screenshots/03-favorites.png)  
   *Список избранных стран из SQLite; свайп для удаления.*

4. **Настройки**  
   ![Настройки](docs/screenshots/04-settings.png)  
   *Тёмная тема, уведомления, информация о приложении.*

Если папки или файлов ещё нет, создайте их и добавьте скриншоты. В README можно оставить заглушки путей выше и заменить после добавления изображений.

---

## Публичный репозиторий

Ссылка на репозиторий (замените на свой):

```text
https://github.com/YOUR_USERNAME/MauiApp_Project
```

После публикации репозитория подставьте сюда реальный URL и при необходимости обновите пути к скриншотам в README (например, `https://github.com/.../blob/main/docs/screenshots/01-countries.png`).

---

## Лицензия

MIT (или укажите свою).
