# IKAMark.Utils.Aggregations

Утилита для работы с агрегациями кодов маркировки (СУЗ): просмотр, фильтрация,
добавление/удаление записей и экспорт в Excel. Настольное приложение на
Avalonia 11 (.NET 8) с доступом к существующей базе PostgreSQL.

Схема базы данных принадлежит другому проекту — здесь только потребление.

---

## Содержание

1. [Возможности](#возможности)
2. [Технологии](#технологии)
3. [Архитектура: как устроен проект](#архитектура-как-устроен-проект)
4. [Структура проекта](#структура-проекта)
5. [Ключевые решения](#ключевые-решения)
6. [Запуск и настройка](#запуск-и-настройка)
7. **[Гайд: добавить кнопку в меню](#гайд-1-добавить-кнопку-в-меню)**
8. **[Гайд: добавить новый экран (View + ViewModel)](#гайд-2-добавить-новый-экран-view--viewmodel)**
9. **[Гайд: добавить новую таблицу в БД](#гайд-3-добавить-новую-таблицу-в-бд)**
10. **[Гайд: добавить сервис](#гайд-4-добавить-сервис-не-связанный-с-бд)**
11. [Правила код-стайла](#правила-код-стайла)
12. [Git: правила работы](#git-правила-работы) 

---

## Возможности

- Просмотр списка агрегаций с сортировкой по дате создания;
- Фильтрация по партии (`PartyId`), типу агрегации и минимальному количеству кодов;
- Добавление и удаление агрегаций;
- Экспорт в Excel (ClosedXML);
- Подключение к RabbitMQ (инфраструктура в `rabbit.lib`).

## Технологии

| Компонент | Версия |
|---|---|
| .NET | 8.0 |
| Avalonia UI | 11.2.5 |
| Avalonia.ReactiveUI (MVVM) | 11.2.5 |
| EF Core + Npgsql | 8.0.x |
| ClosedXML | 0.105.1 |
| RabbitMQ | через `rabbit.lib` |

---

## Архитектура: как устроен проект

Классический MVVM с DI-контейнером. Поток зависимостей строго один:

```
Views (XAML)
   └── DataContext = ViewModel (из DI)
          └── Services / Repositories (из DI)
                 └── AppDbContext (из IDbContextFactory)
```

Правила, из которых вытекает всё остальное:

- **ViewModel ничего не знает про View.** Никаких ссылок на контролы, только
  свойства и команды.
- **ViewModel не ходит в базу напрямую.** Только через репозитории или сервисы.
- **Репозиторий — единственная точка доступа к таблице.** Ручной SQL запрещён.
- **Всё создаётся через DI.** В конструкторах — только интерфейсы,
  регистрация — в `ServiceCollectionExtensions`.

### Навигация между экранами

Механика стандартная для Avalonia-шаблона:

- `ViewLocator.cs` по имени ViewModel находит View:
  `MainViewModel` → `Views/MainView.axaml`, `ExportViewModel` → `Views/ExportView.axaml`
  (суффикс `ViewModel` заменяется на `View`).
- `ScreenRegistry` — список доступных экранов, из которого строится меню.
- Активная вьюмодель хранится в `MainViewModel` и подменяется при выборе
  пункта меню — авалониевский `TransitioningContentControl` отрисовывает её
  через `ViewLocator`.

Это значит: чтобы появился новый экран, нужно **три файла и одна регистрация** —
ViewModel, View, пункт в `ScreenRegistry`. Больше ничего.

---

## Структура проекта

```
IKAMark.Utils.Aggregations/
│
├── Models/                    # Чистые POCO-модели (без атрибутов EF)
│   └── Aggregation.cs         #   + перечисления AggregationType, AggregationStatus
│
├── Data/                      # Всё, что знает про базу
│   ├── AppDbContext.cs        # Контекст: DbSet'ы, инварианты перед записью
│   ├── AggregationConfiguration.cs  # Маппинг сущности на таблицу
│   └── Repositories/
│       ├── IAggregationRepository.cs
│       └── AggregationRepository.cs
│
├── Services/                  # Прикладные сервисы (не про БД):
│                              # navigation, dialogs, экспорт и т.п.
├── ViewModels/                # Экранные модели (ReactiveUI)
├── Views/                     # XAML-экраны
├── Mapping/                   # (устарело — под удаление)
├── Assets/                    # Иконки, ресурсы
│
├── App.axaml(.cs)             # Точка входа Avalonia
├── ServiceCollectionExtensions.cs   # Регистрация всех сервисов в DI
├── ApplicationServiceExtensions.cs  # Расширения Application:
│                                    #   UseMainWindow, WarmUpDatabase
├── ViewLocator.cs             # Преобразование ViewModel -> View
└── appsettings.json           # Строка подключения и настройки
```

## Ключевые решения

- **Схема БД принадлежит другому проекту.** Здесь нет миграций и
  `EnsureCreated` — только маппинг на существующие таблицы.
- **`IDbContextFactory` вместо долгоживущего контекста.** Контекст создаётся
  под каждую операцию — корректно для десктопа и многопоточности.
- **Инварианты данных — в `SaveChanges`.** `InternalCodesCount` всегда синхронен
  содержимому `InternalCodes`, `DateTime` нормализуется под
  `timestamp without time zone`. Правило действует на любого писателя.
- **Прогрев БД на старте.** `WarmUpDatabase` в фоне строит EF-модель и открывает
  соединение, чтобы первый запрос пользователя не «тормозил».

---

## Запуск и настройка

1. PostgreSQL должен быть доступен по адресу из `appsettings.json`:

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=127.0.0.1;Port=5432;Database=IKAMark;User Id=postgres;Password=<пароль>;"
     }
   }
   ```

2. Сборка и запуск:

   ```bash
   dotnet restore
   dotnet run --project IKAMark.Utils.Aggregations.csproj
   ```

3. Для отладки UI доступен DevTools: в Debug-конфигурации нажми `F12`
   в окне приложения.

---

<a name="гайд-1-добавить-кнопку-в-меню"></a>
## Гайд 1: добавить кнопку в меню

Кнопка меню — это пункт списка экранов. Пусть мы добавляем кнопку
«Архив», которая ведёт на экран `ArchiveView`.

**Шаг 1.** Убедись, что экран уже существует (см. Гайд 2). Если экрана ещё нет —
сначала сделай его.

**Шаг 2.** Добавь вьюмодель в DI в `ServiceCollectionExtensions.cs`:

```csharp
services.AddTransient<ArchiveViewModel>();
```

**Шаг 3.** Добавь пункт меню в `ScreenRegistry` (или в коллекцию пунктов меню
`MainViewModel`, если реестр ещё не вынесен в отдельный класс):

```csharp
// ScreenRegistry.cs
public static class ScreenRegistry
{
    public static readonly List<ScreenItem> Screens = new()
    {
        // ... существующие пункты
        new ScreenItem("Выгрузка", typeof(ExportViewModel)),
        new ScreenItem("Архив", typeof(ArchiveViewModel)),   // <- новое
    };
}
```

**Шаг 4.** Готово. Меню строится из реестра, а `ViewLocator` сам найдёт
`Views/ArchiveView.axaml` по имени вьюмодели — XAML меню править не нужно.

Если меню у вас пока статическое (кнопки прямо в XAML `MainView`), а не из
реестра — правильный путь именно реестр: один список, из которого собирается
и меню, и навигация. Перенеси на него при первой возможности.

<a name="гайд-2-добавить-новый-экран-view--viewmodel"></a>
## Гайд 2: добавить новый экран (View + ViewModel)

Полный цикл: три файла, две регистрации. Пример — экран «Архив».

### Шаг 1. ViewModel

Файл `ViewModels/ArchiveViewModel.cs`:

```csharp
using IKAMark.Utils.Aggregations.Data.Repositories;
using IKAMark.Utils.Aggregations.Models;
using ReactiveUI;
using System.Collections.ObjectModel;
using System.Reactive.Disposables;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.ViewModels;

public sealed class ArchiveViewModel : ReactiveObject, IActivatableViewModel
{
    private readonly IAggregationRepository _repository;

    public ArchiveViewModel(IAggregationRepository repository) =>
        _repository = repository;

    public ViewModelActivator Activator { get; } = new();

    // Список для DataGrid/ItemsControl — заполняется асинхронно
    private ObservableCollection<Aggregation> _items = new();
    public ObservableCollection<Aggregation> Items
    {
        get => _items;
        set => this.RaiseAndSetIfChanged(ref _items, value);
    }

    // Команда кнопки: в XAML привязывается как Command="{Binding LoadCommand}"
    public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> LoadCommand { get; }

    public ArchiveViewModel() // для дизайнера XAML
    {
        LoadCommand = ReactiveCommand.Create(() => { });
    }

    public ArchiveViewModel(IAggregationRepository repository)
    {
        _repository = repository;

        LoadCommand = ReactiveCommand.CreateFromTask(LoadAsync);

        // Загружаем данные при каждом открытии экрана
        this.WhenActivated(disposables =>
        {
            LoadCommand.Execute().Subscribe().DisposeWith(disposables);
        });
    }

    private async Task LoadAsync()
    {
        var data = await _repository.GetFilteredAsync(
            type: AggregationStatus.Архивирована);
        Items = new ObservableCollection<Aggregation>(data);
    }
}
```

Принципы, которые видны в этом примере:

- **Зависимости — через конструктор**, никаких `new Repository()` внутри;
- **`WhenActivated`** — загрузка данных происходит при открытии экрана, а не при
  создании приложения;
- **Коллекция заменяется целиком**, а не мутируется по элементу — так проще и
  быстрее для биндинга;
- **Пустой конструктор для дизайнера** — XAML-превью требует конструктор без
  параметров; если превью не используешь, можно не добавлять.

### Шаг 2. View

Файл `Views/ArchiveView.axaml`:

```xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:vm="using:IKAMark.Utils.Aggregations.ViewModels"
             x:Class="IKAMark.Utils.Aggregations.Views.ArchiveView"
             x:DataType="vm:ArchiveViewModel">

    <StackPanel Margin="16" Spacing="12">
        <TextBlock Text="Архив агрегаций" FontSize="24" FontWeight="SemiBold" />

        <Button Content="Обновить"
                Command="{Binding LoadCommand}" />

        <DataGrid Items="{Binding Items}" AutoGenerateColumns="False" IsReadOnly="True">
            <DataGrid.Columns>
                <DataGridTextColumn Header="Код" Binding="{Binding Code}" />
                <DataGridTextColumn Header="Партия" Binding="{Binding PartyId}" />
                <DataGridTextColumn Header="Создана"
                                    Binding="{Binding DateTimeCreate, StringFormat='dd.MM.yyyy HH:mm'}" />
            </DataGrid.Columns>
        </DataGrid>
    </StackPanel>
</UserControl>
```

Файл `Views/ArchiveView.axaml.cs` — минимальный code-behind, только конструктор:

```csharp
using Avalonia.Controls;

namespace IKAMark.Utils.Aggregations.Views;

public partial class ArchiveView : UserControl
{
    public ArchiveView() => InitializeComponent();
}
```

> Правило: **в code-behind ничего, кроме `InitializeComponent`.** Вся логика —
> во ViewModel. Если очень нужно подписаться на событие контрола — используй
> команду или interaction, а не code-behind.

### Шаг 3. Регистрации

В `ServiceCollectionExtensions.cs`:

```csharp
services.AddTransient<ArchiveViewModel>();
```

В меню — см. Гайд 1.

### Как работает связка

1. Пользователь выбирает пункт меню → `MainViewModel` меняет `ActiveScreen`.
2. `ViewLocator` получает тип `ArchiveViewModel` → строит `ArchiveView`
   и выставляет её `DataContext`.
3. Avalonia вызывает `WhenActivated` → срабатывает загрузка данных.

<a name="гайд-3-добавить-новую-таблицу-в-бд"></a>
## Гайд 3: добавить новую таблицу в БД

Шаблон одинаковый для любой сущности — по аналогии с `Aggregation`.

**Шаг 1. Модель** — `Models/SomeEntity.cs`: чистый класс, без атрибутов EF:

```csharp
namespace IKAMark.Utils.Aggregations.Models;

public sealed class SomeEntity
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
```

**Шаг 2. Конфигурация** — `Data/SomeEntityConfiguration.cs`:

```csharp
using IKAMark.Utils.Aggregations.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IKAMark.Utils.Aggregations.Data;

public sealed class SomeEntityConfiguration : IEntityTypeConfiguration<SomeEntity>
{
    public void Configure(EntityTypeBuilder<SomeEntity> builder)
    {
        builder.ToTable("SomeEntities");   // имя существующей таблицы
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        builder.Property(e => e.CreatedAt)
            .HasColumnType("timestamp without time zone");
    }
}
```

Контекст подхватит конфигурацию автоматически через
`ApplyConfigurationsFromAssembly` — регистрировать вручную не нужно.

**Шаг 3. DbSet** — одно свойство в `AppDbContext`:

```csharp
public DbSet<SomeEntity> SomeEntities => Set<SomeEntity>();
```

**Шаг 4. Репозиторий** — `Data/Repositories/ISomeEntityRepository.cs` + реализация.
Фильтры — LINQ-условиями, без ручного SQL:

```csharp
public interface ISomeEntityRepository
{
    Task<List<SomeEntity>> GetAllAsync(CancellationToken ct = default);
    Task SaveAsync(SomeEntity entity, CancellationToken ct = default);
}

public sealed class SomeEntityRepository(IDbContextFactory<AppDbContext> factory)
    : ISomeEntityRepository
{
    public async Task<List<SomeEntity>> GetAllAsync(CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        return await db.SomeEntities.AsNoTracking().ToListAsync(ct);
    }

    public async Task SaveAsync(SomeEntity entity, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var exists = await db.SomeEntities.AnyAsync(e => e.Id == entity.Id, ct);
        if (exists)
            db.SomeEntities.Update(entity);
        else
            db.SomeEntities.Add(entity);
        await db.SaveChangesAsync(ct);
    }
}
```

**Шаг 5. DI** — регистрация в `ServiceCollectionExtensions`:

```csharp
services.AddSingleton<ISomeEntityRepository, SomeEntityRepository>();
```

**Шаг 6.** Экран для работы с сущностью — по Гайду 2.

> Помни: миграции выполняет другой проект. Таблица должна быть создана там,
> прежде чем утилита начнёт с ней работать. Здесь миграции не генерируются
> и `EnsureCreated` не вызывается — намеренно.

<a name="гайд-4-добавить-сервис-не-связанный-с-бд"></a>
## Гайд 4: добавить сервис (не связанный с БД)

Пример — сервис диалогов.

**Шаг 1.** Интерфейс + реализация в `Services/`:

```csharp
namespace IKAMark.Utils.Aggregations.Services;

public interface IDialogService
{
    Task ShowInfoAsync(string title, string message);
}

public sealed class DialogService : IDialogService
{
    public async Task ShowInfoAsync(string title, string message)
    {
        // реализация через Avalonia dialogs
    }
}
```

**Шаг 2.** Регистрация в `ServiceCollectionExtensions`:

```csharp
services.AddSingleton<IDialogService, DialogService>();
```

**Шаг 3.** Зависимости — через конструктор во ViewModel:

```csharp
public ExportViewModel(IAggregationRepository repository, IDialogService dialogs)
{
    _repository = repository;
    _dialogs = dialogs;
}
```
  
---

## Правила код-стайла

- Файл-скоупед неймспейсы;
- Классы без наследников — `sealed`;
- `CancellationToken` в каждой асинхронной операции;
- Primary constructor — для классов с одной инъекцией;
- Папка появляется, когда в ней два-три файла и больше — без `Configurations/`
  ради одного файла;
- Ручной SQL запрещён — доступ к данным только через репозитории EF Core;
- Один источник истины для каждой настройки: строка подключения живёт в
  `appsettings.json` и больше нигде;
- В code-behind View — только `InitializeComponent`.

## Git: правила работы

- `main` — защищённая ветка, force push запрещён;
- Перед пушем — `git pull --rebase origin main`;
- Коммиты — на русском или английском, но единообразно; кратко, в повелительном
  наклонении: «Добавить репозиторий агрегаций», а не «Добавил репозиторий»;
- Не коммитим `bin/`, `obj/`, `.vs/`, `*.user` — следим, что `.gitignore` актуален.

---
  
 
