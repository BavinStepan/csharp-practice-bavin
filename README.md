# Симулятор лифтов - пошаговая модель дома с диспетчеризацией

Учебная практика, тема № 4. Соло-реализация.

## О проекте

В доме с несколькими лифтами каждый вызов нужно отдать конкретной машине. От этого
решения зависит, сколько человек стоит на этаже, какая машина наматывает лишние
этажи и что происходит, когда кабина уже полна.

На глаз такие решения не сравнить: сценарии каждый раз разные, время идёт
по-разному, а «кажется, так быстрее» - не аргумент. Нужен инструмент, который
проигрывает одну и ту же нагрузку по одним и тем же правилам и показывает разницу
в цифрах.

Симулятор лифтов - это пошаговая модель дома. Пассажиры появляются на этажах
в заданные тики, диспетчер раздаёт вызовы по выбранной стратегии, лифты едут,
открывают двери, сажают и высаживают людей. Прогон воспроизводим: одинаковый
сценарий всегда даёт одинаковый результат, поэтому стратегии сравниваются честно.

## Как это работает

1. Пассажир появляется на этаже в заданный тик и создаёт вызов «этаж + направление»
   (`Building.AddPassenger`).
2. Диспетчер выбирает машину по стратегии (`IDispatchStrategy.Choose`) и назначает ей вызов.
3. Лифт едет на один этаж за тик (`Elevator.Step`); по прибытии открывает двери и начинает стоянку.
4. Двери открыты два тика: за это время выходят пассажиры с нужным этажом и садятся
   те, кому хватает мест (`Simulation.ServeFloor`).
5. Если места не хватило, пассажир остаётся ждать следующего рейса, отказ учитывается
   (`Elevator.TryBoard`, `Passenger.Refuse`).
6. В конце прогона считается отчёт (`Simulation.Report`): доставлено, отказов, среднее
   и максимальное ожидание, пробег по каждой машине.

## Возможности

1. движение кабины по тикам и остановка на этаже вызова - `Elevator.Step`, `Simulation.Tick`;
2. посадка, поездка и высадка на нужном этаже - `Elevator.TryBoard`, `Elevator.Unload`;
3. ограничение вместимости и учёт отказов - `Elevator.HasFreeSeat`, `Passenger.Refuse`;
4. диспетчер «ближайшая свободная машина» - `NearestIdleStrategy`;
5. попутные остановки SCAN - `ScanStrategy`, `Elevator.NextTarget`;
6. сценарий нагрузки и отчёт - `Scenario`, `Simulation.RunUntilIdle`, `SimulationReport`;
7. сервисный режим с переназначением вызовов - `Building.EnterMaintenance`, `ElevatorState.Maintenance`;
8. сохранение и восстановление состояния - `Simulation.Capture`, `Simulation.Restore`, `SimulationSnapshotJson`.

## Технологии

1. .NET 10, C# - всё решение;
2. xUnit - модульные и сценарные тесты;
3. coverlet + ReportGenerator - покрытие строк;
4. GitHub Actions - сборка и тесты на каждый pull request;
5. System.Text.Json - формат файла состояния.

## Структура репозитория

```text
csharp-practice-bavin/
  Elevator.slnx              - решение
  src/ElevatorSim.Core/      - бизнес-логика: домен, диспетчеризация, симуляция, хранение
  src/ElevatorSim.App/       - консоль: демо-прогон, сохранение состояния в файл
  tests/ElevatorSim.Tests/   - 44 теста
  docs/PLAN.md               - план работ по дням
  docs/STORIES.md            - истории, сценарии и матрица трассировки
  docs/ARCHITECTURE.md       - архитектура и диаграммы
  .github/workflows/ci.yml   - сборка и тесты
```

Правило зависимостей: `ElevatorSim.Core` не знает про `Console` и файлы,
`ElevatorSim.App` вызывает только публичные контракты `Core`,
`ElevatorSim.Tests` ссылается только на `Core`.

## Основные классы

| Класс | Ответственность | Файл |
| --- | --- | --- |
| `Simulation` | один тик мира, прогон сценария, отчёт, сохранение и восстановление | [Simulation.cs](src/ElevatorSim.Core/Simulation.cs) |
| `Building` | дом: этажи, машины, очередь вызовов, ожидающие пассажиры | [Building.cs](src/ElevatorSim.Core/Domain/Building.cs) |
| `Elevator` | кабина: движение, двери, посадка и высадка, лимит мест | [Elevator.cs](src/ElevatorSim.Core/Domain/Elevator.cs) |
| `Passenger` | пассажир и его тайминги: прибытие, посадка, высадка, отказ | [Passenger.cs](src/ElevatorSim.Core/Domain/Passenger.cs) |
| `HallCall` | вызов с этажа: этаж, направление, тик создания | [HallCall.cs](src/ElevatorSim.Core/Domain/HallCall.cs) |
| `NearestIdleStrategy` | выбор ближайшей свободной машины, ничья по номеру | [NearestIdleStrategy.cs](src/ElevatorSim.Core/Dispatching/NearestIdleStrategy.cs) |
| `ScanStrategy` | отдаёт вызов машине, которая уже едет в ту сторону | [ScanStrategy.cs](src/ElevatorSim.Core/Dispatching/ScanStrategy.cs) |
| `Scenario` | нагрузка: кто, откуда, куда и на каком тике появляется | [Scenario.cs](src/ElevatorSim.Core/Scenario.cs) |
| `SimulationReport` | доставлено, отказы, среднее и максимальное ожидание, пробег | [SimulationReport.cs](src/ElevatorSim.Core/SimulationReport.cs) |
| `SimulationSnapshotJson` | сериализация состояния в JSON | [SimulationSnapshotJson.cs](src/ElevatorSim.Core/Storage/SimulationSnapshotJson.cs) |

## Быстрый старт

Нужен .NET 10 SDK.

```powershell
git clone https://github.com/BavinStepan/csharp-practice-bavin.git
cd csharp-practice-bavin
dotnet build Elevator.slnx -c Release
dotnet run --project src/ElevatorSim.App -c Release
```

Демо прогоняет сценарий «утренний час пик» двумя стратегиями, печатает таблицу
сравнения, затем сохраняет состояние в `simulation.json` и восстанавливает его.

## Пример вывода

```text
Сценарий «утренний час пик»: 20 пассажиров, 10 этажей, 2 лифта

Стратегия             Доставлено  Отказов  Среднее  Максимум  Пробег
ближайший свободный           20        0    21,60        56      79
SCAN                          20        5    22,90        64      62

Состояние сохранено в simulation.json и восстановлено на тике 15
```

Вывод: «ближайший свободный» даёт меньшее среднее ожидание, но наматывает больше
пробега; SCAN экономит этажи, но, проезжая заполненные этажи, чаще отказывает.

## Тесты и покрытие

44 теста: движение и стоянка, посадка и вместимость, диспетчеризация, SCAN,
статистика, сервис, сохранение состояния. Сценарные тесты помечены историей
и Test Story, поэтому связаны с `docs/STORIES.md`.

```powershell
dotnet test Elevator.slnx -c Release
```

Покрытие строк `Core` - 96,6 % (веток 90,5 %). Пересчёт:

```powershell
dotnet test Elevator.slnx -c Release --collect:"XPlat Code Coverage" --results-directory TestResults
dotnet tool restore
dotnet reportgenerator "-reports:TestResults/**/coverage.cobertura.xml" "-targetdir:TestResults/coverage-report" "-reporttypes:TextSummary"
```

Итог - в `TestResults/coverage-report/Summary.txt`. CI считает покрытие на каждом PR
и печатает отчёт в Summary запуска.

## Документация

1. План работ и контрольные точки: [docs/PLAN.md](docs/PLAN.md)
2. Истории, сценарии и матрица трассировки: [docs/STORIES.md](docs/STORIES.md)
3. Архитектура и диаграммы: [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md)

## История разработки

Работа велась по GitHub-workflow: `main` -> ветка -> PR -> merge commit.
Всего 19 PR: [список pull request](https://github.com/BavinStepan/csharp-practice-bavin/pulls?q=is%3Apr).

| Этап | Pull request |
| --- | --- |
| Документация: план, истории, архитектура, правки ревью | #1-#5 |
| Скелет решения, Core / App / Tests, CI | #6 |
| Движение кабины по тикам | #7 |
| Поездка пассажира: посадка, выезд, вызовы кабины | #8 |
| Вместимость и учёт отказов | #9 |
| Диспетчер как стратегия | #10 |
| Попутные остановки SCAN | #11 |
| Статистика и сравнение стратегий | #13 |
| Сервисный режим | #14 |
| Сохранение состояния в JSON | #15 |
| Отметки в плане и code freeze | #12, #16 |
| README проекта | #17 |
| Метки историй и Theory в тестах | #18 |
| Ссылки на файлы классов в README | #19 |

## Об использовании ИИ

При подготовке документации (`PLAN.md`, `STORIES.md`, `ARCHITECTURE.md`) использовался
ИИ-ассистент.

## Статус проекта

Все восемь историй реализованы. Проект готов к проверке.
