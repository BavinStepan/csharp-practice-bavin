# Архитектура: Симулятор лифтов

Документ описывает, из каких частей состоит решение и почему они разделены именно так.
Код в дни 6–9 пишется по этой схеме.

## 1. Структура решения

```
src/
├── ElevatorSim.Core/     бизнес-логика: домен, диспетчеризация, симуляция, статистика
└── ElevatorSim.App/      консольный интерфейс: меню, ввод, отрисовка кадра
tests/
└── ElevatorSim.Tests/    модульные и сценарные тесты Core
```

Правило зависимостей:

- `Core` не ссылается на `App`, не использует `Console`, файлы и сеть.
- `App` ссылается на `Core` и знает только про его публичные контракты.
- `Tests` ссылается **только** на `Core` — если тест требует консоль, значит логика утекла не туда.

Причина такой границы простая: симуляцию нужно прогонять тысячами тиков в тестах, без ввода с клавиатуры и без ожидания. Всё, что мешает этому, живёт в `App`.

## 2. Диаграмма классов

```mermaid
classDiagram
    class Simulation {
        +int CurrentTick
        +Building Building
        +SimulationStatistics Statistics
        +Tick() void
        +Run(int ticks) void
    }

    class Building {
        +int Floors
        +IReadOnlyList~Elevator~ Elevators
        +IReadOnlyList~HallCall~ HallCalls
        +AddHallCall(int floor, Direction direction) void
    }

    class Elevator {
        +int Id
        +int CurrentFloor
        +ElevatorState State
        +Direction Direction
        +int Capacity
        +int PassengerCount
        +int Distance
        +Step() void
    }

    class HallCall {
        +int Floor
        +Direction Direction
        +int CreatedAtTick
    }

    class Passenger {
        +int From
        +int To
        +int ArrivedAtTick
        +int BoardedAtTick
        +int DeliveredAtTick
        +int WaitTicks
    }

    class IDispatchStrategy {
        <<interface>>
        +Choose(elevators, call) Elevator
    }

    class NearestIdleStrategy {
        +Choose(elevators, call) Elevator
    }

    class ScanStrategy {
        +Choose(elevators, call) Elevator
    }

    class SimulationReport {
        +double AverageWait
        +int MaxWait
        +int Delivered
        +int Refused
        +int LastTick
        +DistanceByElevator()
    }

    class ElevatorState {
        <<enumeration>>
        Idle
        MovingUp
        MovingDown
        DoorsOpen
        Maintenance
    }

    class Direction {
        <<enumeration>>
        Up
        Down
        None
    }

    Simulation --> Building
    Simulation --> IDispatchStrategy
    Simulation --> SimulationReport
    Building --> Elevator
    Building --> HallCall
    Elevator --> ElevatorState
    Elevator --> Direction
    Elevator --> Passenger
    IDispatchStrategy <|.. NearestIdleStrategy
    IDispatchStrategy <|.. ScanStrategy
    Simulation ..> Passenger
```

Стратегии подключаются через `IDispatchStrategy`: симуляция не знает, какая из них работает, поэтому одну и ту же сцену можно прогнать дважды и сравнить (US-06).

## 3. Диаграмма состояний лифта

```mermaid
stateDiagram-v2
    [*] --> Idle

    Idle --> DoorsOpen : вызов на текущем этаже
    Idle --> MovingUp : ближайший вызов выше
    Idle --> MovingDown : ближайший вызов ниже

    MovingUp --> DoorsOpen : этаж с вызовом
    MovingDown --> DoorsOpen : этаж с вызовом

    DoorsOpen --> MovingUp : двери закрыты, есть вызов выше
    DoorsOpen --> MovingDown : двери закрыты, есть вызов ниже
    DoorsOpen --> Idle : вызовов не осталось

    Idle --> Maintenance : вывод из обслуживания
    DoorsOpen --> Maintenance : вывод из обслуживания
    Maintenance --> Idle : возврат в обслуживание
```

Правила переходов, которые проверяются тестами:

- из `DoorsOpen` нельзя перейти в `MovingUp`, пока двери не закрыты;
- при перегрузе лифт остаётся в `DoorsOpen`, сколько бы тиков ни прошло;
- в `Maintenance` машина не реагирует на вызовы, пока её не вернули в строй.

## 4. Ключевые решения

### Порядок внутри тика

Шаги внутри тика идут строго по порядку, иначе прогон перестаёт быть воспроизводимым:

1. прибытия пассажиров сценария и создание вызовов;
2. назначение вызовов диспетчером;
3. двери и стоянка: высадка, посадка в пределах лимита, уменьшение остатка стоянки, закрытие на нуле; тик открытия — первый из двух, поэтому двери, открытые в тике T, закрываются в T+2, а движение начинается в T+3;
4. движение: сдвиг на один этаж; машина, закрывшая двери в этом тике, едет только со следующего;
5. учёт: инкремент тика и фиксация времени ожидания.

Из этого порядка следуют конкретные номера тиков в сценариях из `STORIES.md`: в TS-01 лифт оказывается на этаже вызова на тике 1, открывает двери на тике 2 и начинает движение на тике 5.

**Симуляция по тикам, а не по событиям.** Тик — это атомарный шаг, за который каждый лифт делает ровно одно действие. Это делает прогон воспроизводимым: один и тот же сценарий всегда даёт один и тот же результат, а тест может проверить состояние на любом шаге, а не только в конце.

**Диспетчер — интерфейс, а не ветвление внутри лифта.** Лифт умеет только ехать и открывать двери. Решение «кто поедет» принимает отдельный объект. Так две стратегии живут рядом и сравниваются на одном сценарии.

**Пассажир — полноценная сущность.** Он мог быть просто счётчиком, но тогда не посчитать время ожидания. Пассажир запоминает тик прибытия, посадки и высадки, статистика считается из этих отметок.

**Никакой случайности.** Сценарий нагрузки — это список «на таком тике на таком этаже появился такой пассажир». Случайный генератор дал бы неповторяемые тесты, поэтому его нет.

**Вместимость — инвариант лифта.** Публичного сеттера у счётчика пассажиров нет: изменить его можно только посадкой и высадкой, обе проходят через проверку лимита.

## 5. Тестируемость

| Что нужно проверить | Через что проверяется |
|---|---|
| Доехал ли лифт | `Elevator.CurrentFloor` после `Simulation.Tick()` |
| Открылись ли двери | `Elevator.State == DoorsOpen` |
| Заполненная кабина | `PassengerCount` не растёт, пассажир остаётся в очереди, отказ учтён |
| Выбор машины | `IDispatchStrategy` как отдельный объект, подменяется на тестовую реализацию |
| Время ожидания | `Passenger.WaitTicks` после доставки |
| Сервис | флаг обслуживания на `Elevator` |

Всё, что могло бы сделать тест нестабильным — время, случайность, консоль, — либо отсутствует, либо спрятано за абстракцией. Поэтому прогон на 1000 тиков в тесте занимает миллисекунды.

## 6. Как истории ложатся на код

| История | Компонент |
|---|---|
| US-01, US-02 | `Elevator.Step`, `Building.AddHallCall` |
| US-03 | `Elevator.Capacity`, посадка и высадка |
| US-04 | `NearestIdleStrategy` |
| US-05 | `ScanStrategy` |
| US-06 | `Scenario`, `Simulation.RunUntilIdle`, `SimulationReport` |
| US-07 | `Building.EnterMaintenance`, `ElevatorState.Maintenance` |
| US-08 | `Simulation.Capture` / `Simulation.Restore`, `SimulationSnapshotJson` |

## 7. Что можно расширить позже

- вес пассажиров вместо счётчика мест;
- несколько зданий с общим диспетчером;
- визуализация кадра в окне вместо консоли — `Core` при этом не меняется, потому что он про `Console` не знает.
