# Архитектура модуля

В этом документе описывается архитектура продукта — симулятор прохождения поездов по маршруту,
разработанная на основании [требований](requirements.md).

## Системная архитектура

* Продукт не имеет системной архитектуры, поскольку его предполагается использовать
  в качестве модуля, встраиваемого в иные продукты.

#### UML-диаграмма системы
```mermaid
---
title: Diagram of the system of the project
---
flowchart TB
    nodeLab1([Lab1])
```

## Архитектура модулей

* Исходя из вышеуказанного предполагаемого использования продукта, весь продукт
  представляет собой один модуль — библиотеку Lab1, который должен тестировать
  маршруты поездов на проходимость.
* Сам модуль Lab1 состоит из следующих подмодулей:
    * Подмодуль Physics, ответственный за расчёт физики процессов
    * Подмодуль Simulation, ответственный за симуляцию маршрутов поездов, основной подмодуль

#### UML-диаграмма модуля "Lab1"

```mermaid
---
title: Lab1 submodule diagram
---
flowchart LR
    nodePhysics([Physics])
    nodeSimulation([Simulation])
    nodePhysics --> nodeSimulation
```

### Архитектура подмодуля "Physics"

Этот подмодуль представляет собой набор классов и связей между ними,
которые выполняют расчёт физических параметров объектов симуляции.

#### UML-диаграмма подмодуля "Physics"

```mermaid
---
title: Diagram of the module Physics
---
%%{
  init: {
    'theme': 'base',
    'classDiagram': { 'curve': 'catmullRom' },
  }
}%%
classDiagram
    direction TB
    class MaterialPoint {
        -readonly Mass _objectMass
        -LinearVelocity _velocity
        -LinearAcceleration _acceleration
        -UpdateVelocity(Time TimeStep) void
        +ApplyForce(Force CurrentForce) void
        +GetDisplacementForTime(Time TimeStep) Coordinate
        +getVelocity() LinearVelocity
    }
    class Coordinate {
        -readonly double _value
        +operator+(Coordinate Other) Coordinate
        +operator-(Coordinate Other) Coordinate
        +operator<(Coordinate Other) bool
        +operator==(Coordinate Other) bool
        +ScaleBy(double Multiplier) Coordinate
        +ToSiUnit() double
        +ToKilometersTonnsHours() double
        +ToImperialUnit() double
        +ToSgsUnit() double
        +FromSiUnit(double Value)$ Coordinate
        +FromKilometersTonnsHours(double Value)$ Coordinate
        +FromImperialUnit(double Value)$ Coordinate
        +FromSgsUnit(double Value)$ Coordinate
    }
    class LinearVelocity {
        -readonly double _value
        +operator+(LinearVelocity Other) LinearVelocity
        +operator-(LinearVelocity Other) LinearVelocity
        +operator<(LinearVelocity Other) bool
        +operator==(LinearVelocity Other) bool
        +ScaleBy(double Multiplier) LinearVelocity
        +MultiplyBy(Time TimeStep) Coordinate
        +ToSiUnit() double
        +ToKilometersTonnsHours() double
        +ToImperialUnit() double
        +ToSgsUnit() double
        +FromSiUnit(double Value)$ LinearVelocity
        +FromKilometersTonnsHours(double Value)$ LinearVelocity
        +FromImperialUnit(double Value)$ LinearVelocity
        +FromSgsUnit(double Value)$ LinearVelocity
    }
    class LinearAcceleration {
        -readonly double _value
        +operator+(LinearAcceleration Other) LinearAcceleration
        +operator-(LinearAcceleration Other) LinearAcceleration
        +operator<(LinearAcceleration Other) bool
        +operator==(LinearAcceleration Other) bool
        +ScaleBy(double Multiplier) LinearAcceleration
        +MultiplyBy(Time TimeStep) LinearVelocity
        +ToSiUnit() double
        +ToKilometersTonnsHours() double
        +ToImperialUnit() double
        +ToSgsUnit() double
        +FromSiUnit(double Value)$ LinearAcceleration
        +FromKilometersTonnsHours(double Value)$ LinearAcceleration
        +FromImperialUnit(double Value)$ LinearAcceleration
        +FromSgsUnit(double Value)$ LinearAcceleration
    }
    class Force {
        -readonly double _value
        +operator+(Force Other) Force
        +operator-(Force Other) Force
        +operator<(Force Other) bool
        +operator==(Force Other) bool
        +ScaleBy(double Multiplier) Force
        +DivideBy(Mass Other) LinearAcceleration
        +ToSiUnit() double
        +ToKilometersTonnsHours() double
        +ToImperialUnit() double
        +ToSgsUnit() double
        +FromSiUnit(double Value)$ Force
        +FromKilometersTonnsHours(double Value)$ Force
        +FromImperialUnit(double Value)$ Force
        +FromSgsUnit(double Value)$ Force
    }
    class Mass {
        -readonly double _value
        +operator+(Mass Other) Mass
        +operator-(Mass Other) Mass
        +operator<(Mass Other) bool
        +operator==(Mass Other) bool
        +ScaleBy(double Multiplier) Mass
        +ToSiUnit() double
        +ToKilometersTonnsHours() double
        +ToImperialUnit() double
        +ToSgsUnit() double
        +FromSiUnit(double Value)$ Mass
        +FromKilometersTonnsHours(double Value)$ Mass
        +FromImperialUnit(double Value)$ Mass
        +FromSgsUnit(double Value)$ Mass
    }
    class Time {
        -readonly double _value
        +operator+(Time Other) Time
        +operator-(Time Other) Time
        +operator<(Time Other) bool
        +operator==(Time Other) bool
        +ScaleBy(double Multiplier) Time
        +ToSiUnit() double
        +ToKilometersTonnsHours() double
        +ToImperialUnit() double
        +ToSgsUnit() double
        +ToMinutes() double
        +FromSiUnit(double Value)$ Time
        +FromKilometersTonnsHours(double Value)$ Time
        +FromImperialUnit(double Value)$ Time
        +FromSgsUnit(double Value)$ Time
        +FromMinutes(double Value)$ Time
    }

    MaterialPoint <--* Mass
    MaterialPoint <--* LinearAcceleration
    MaterialPoint <--* LinearVelocity
    Time <.. LinearAcceleration
    Time <.. LinearVelocity
    Time <.. MaterialPoint
    Coordinate <.. MaterialPoint
    Coordinate <.. LinearVelocity
    Force <.. MaterialPoint
    Mass <.. Force
    LinearAcceleration <.. Force
    LinearVelocity <.. LinearAcceleration
```

#### Класс MaterialPoint

Данный класс представляет модель тела "Материальная точка", размер которого игнорируется.
Основной класс подсистемы.
Передвигается по линейным законам, имеет массу и скорость.
К материальной точке может быть приложена равнодействующая сила.
Материальная точка имеет метод, возвращающий её перемещение за указанный отрезок времени.
Материальная точка содержит метод получения скорости.

#### Класс Coordinate

Данный класс представляет координату объекта, то есть проекцию радиус-вектора объекта на некую ось.
Координату можно складывать или вычитать, сравнивать с другой координатой и домножать на число.
Содержит методы перевода величины в указанные системы величин,
а также статические методы конструкции объекта из них.

Значение хранится в метрах.
Единицы измерения:
* Метры — СИ
* Сантиметры — СГС
* Мили (сухопутные) — Имперская система мер
* Километры — Километры, тонны, часы

#### Класс Time

Данный класс представляет значение промежутка времени как абсолютной величины.
При создании объекта производится валидность входных данных, при не-валидности выбрасывается исключение.
Промежуток времени можно складывать или вычитать, сравнивать с другим промежутком времени и домножать на число.
Содержит методы перевода величины в указанные системы величин,
а также статические методы конструкции объекта из них.

Значение хранится в секундах.
Единицы измерения:
* Секунды — СИ, СГС
* Минуты — вне системы
* Часы — Имперская система мер, Километры, тонны, часы

#### Класс Mass

Данный класс представляет значения массы как абсолютной величины.
При создании объекта производится валидность входных данных, при не-валидности выбрасывается исключение.
Массу можно складывать или вычитать, сравнивать с другой массой и домножать на число.
Содержит методы перевода величины в указанные системы величин,
а также статические методы конструкции объекта из них.

Значение хранится в килограммах.
Единицы измерения:
* Килограммы — СИ
* Граммы — СГС
* Фунты (британские) — Имперская система мер
* Тонны — Километры, тонны, часы

#### Класс LinearVelocity
Данный класс представляет линейную скорость объекта, то есть проекцию вектора скорости объекта на некую ось.
Скорость можно складывать или вычитать, сравнивать с другой скоростью и домножать на число.
Содержит метод умножения на время,
возвращающий изменение координаты за указанный промежуток времени при данной скорости.
Содержит методы перевода величины в указанные системы величин,
а также статические методы конструкции объекта из них.

Значение хранится в метрах за секунду.
Единицы измерения:
* Метры за секунду — СИ
* Сантиметры за секунду — СГС
* Мили за час — Имперская система мер
* Километры за час — Километры, тонны, часы

#### Класс LinearAcceleration

Данный класс представляет линейное ускорение объекта, то есть проекцию вектора ускорения объекта на некую ось.
Ускорение можно складывать или вычитать, сравнивать с другим ускорением и домножать на число.
Содержит метод умножения на время, возвращающий изменение скорости за указанный промежуток времени при данном ускорении.
Содержит методы перевода величины в указанные системы величин,
а также статические методы конструкции объекта из них.

Значение хранится в метрах за секунду в квадрате.
Единицы измерения:
* Метры за секунду в квадрате — СИ
* Сантиметры за секунду в квадрате — СГС
* Мили за час в квадрате — Имперская система мер
* Километры за час в квадрате — Километры, тонны, часы

#### Класс Force
Данный класс представляет силу, действующую на объект как проекцию вектора силы на некую ось.
Силу можно складывать или вычитать, сравнивать с другой силой и домножать на число.
Содержит метод деления на массу, возвращающий линейное ускорение тела указанной массы при условии того,
что данная сила является равнодействующей.
Содержит методы перевода величины в указанные системы величин,
а также статические методы конструкции объекта из них.

Значение хранится в Ньютонах.
Единицы измерения:
* Ньютоны — СИ
* Дина — СГС
* Фунты на мили за час в квадрате — Имперская система мер
* Тонны на километры за час в квадрате — Километры, тонны, часы

### Архитектура подмодуля "Simulation"

Этот подмодуль представляет собой набор классов и связей между ними,
с которым взаимодействует пользователь, передавая значения и получая результат симуляции.

#### UML-диаграмма подмодуля "Simulation"

```mermaid
---
title: Diagram of the module Simulation
---
%%{
  init: {
    'theme': 'base',
    'classDiagram': { 'curve': 'catmullRom' },
  }
}%%
classDiagram
    direction TB
    class Route {
        -readonly IEnumerable~IRoutePart~ _segments
        -readonly Speed _endSpeedLimit
        +StartSimulation(IMovable movable, Time precision) SimulationResult
    }
    class IMovable {
        <<interface>>
        +TryApplyForce(Force CurrentForce)* bool
        +GetDisplacementForTime(Time TimeStep)* Coordinate
        +getVelocity()* LinearVelocity
    }
    class IRoutePart {
        <<interface>>
        +getForce()* Force
        +getSpeedLimit()* LinearVelocity?
        +getWaitingTime()* Time
    }
    class RouteBuilder {
        -IEnumerable~IRoutePart~ _segments
        -Speed _endSpeedLimit
        +AddSegment(IRoutePart segment) RouteBuilder
        +setEndSpeedLimit(Speed endSpeedLimit) RouteBuilder
        +Build() Route
    }
    class Train {
        -MaterialPoint _point
        -readonly Force _maxForce
        +TryApplyForce(Force CurrentForce) bool
        +GetDisplacementForTime(Time TimeStep) Coordinate
        +getVelocity() LinearVelocity
    }
    class BasicSegment {
        -readonly Coordinate _length
        +getForce() Force
        +getSpeedLimit() LinearVelocity?
        +getWaitingTime() Time
    }
    class ForceSegment {
        -readonly Coordinate _length
        -readonly Force _force
        +getForce() Force
        +getSpeedLimit() LinearVelocity?
        +getWaitingTime() Time
    }
    class Station {
        -readonly LinearVelocity _speedLimit
        -redonly Time _waitingTime
        +getForce() Force
        +getSpeedLimit() LinearVelocity?
        +getWaitingTime() Time
    }
    class SimulationResult {
        <<abstract>>
    }
    class IErrorWriter {
        <<interface>>
        +getError()* String
    }
    class SimulationSuccess {
        +readonly Time simulationTime
        +getSimulationTime() Time
    }
    class SimulationError {
        +readonly IErrorWriter errorWriter
        +getErrorWriter() IErrorWriter
    }
    class SpeedLimitViolatedWriter {
        +readonly String message
        +getError() String
    }
    class ForceLimitViolatedWriter {
        +readonly String message
        +getError() String
    }
    class ObjectMovedBackwardsWriter {
        +readonly String message
        +getError() String
    }
    class ObjectStoppedWriter {
        +readonly String message
        +getError() String
    }

    IMovable <|.. Train
    IMovable <.. Route
    SimulationResult <.. Route
    Route <--* IRoutePart
    Route <.. RouteBuilder
    RouteBuilder <--* IRoutePart
    IRoutePart <|.. BasicSegment
    IRoutePart <|.. ForceSegment
    IRoutePart <|.. Station
    SimulationResult <|-- SimulationError
    SimulationResult <|-- SimulationSuccess
    SimulationError <--* IErrorWriter
    IErrorWriter <|.. SpeedLimitViolatedWriter
    IErrorWriter <|.. ForceLimitViolatedWriter
    IErrorWriter <|.. ObjectMovedBackwardsWriter
    IErrorWriter <|.. ObjectStoppedWriter
```