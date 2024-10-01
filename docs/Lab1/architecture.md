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
    class MaterialPointSimulator {
        -readonly Mass _objectMass
        -readonly Time _simulationPrecision
        -LinearVelocity _velocity
        -LinearAcceleration _acceleration
        -UpdateVelocity() void
        +ApplyForce(Force currentForce) void
        +DoElementaryMovement() Coordinate
        +getVelocity() LinearVelocity
        +getAcceleration() LinearAcceleration
        +getElementaryTime() Time
    }
    class Coordinate {
        -readonly double _value
        +operator+(Coordinate other) Coordinate
        +operator-(Coordinate other) Coordinate
        +operator<(Coordinate other) bool
        +operator==(Coordinate other) bool
        +ScaleBy(double multiplier) Coordinate
        +ToSiUnit() double
        +ToKilometersTonnsHours() double
        +ToImperialUnit() double
        +ToSgsUnit() double
        +FromSiUnit(double value)$ Coordinate
        +FromKilometersTonnsHours(double value)$ Coordinate
        +FromImperialUnit(double value)$ Coordinate
        +FromSgsUnit(double value)$ Coordinate
    }
    class LinearVelocity {
        -readonly double _value
        +operator+(LinearVelocity other) LinearVelocity
        +operator-(LinearVelocity other) LinearVelocity
        +operator<(LinearVelocity other) bool
        +operator==(LinearVelocity other) bool
        +ScaleBy(double multiplier) LinearVelocity
        +MultiplyBy(Time timeStep) Coordinate
        +ToSiUnit() double
        +ToKilometersTonnsHours() double
        +ToImperialUnit() double
        +ToSgsUnit() double
        +FromSiUnit(double value)$ LinearVelocity
        +FromKilometersTonnsHours(double value)$ LinearVelocity
        +FromImperialUnit(double value)$ LinearVelocity
        +FromSgsUnit(double value)$ LinearVelocity
    }
    class LinearAcceleration {
        -readonly double _value
        +operator+(LinearAcceleration other) LinearAcceleration
        +operator-(LinearAcceleration other) LinearAcceleration
        +operator<(LinearAcceleration other) bool
        +operator==(LinearAcceleration other) bool
        +ScaleBy(double multiplier) LinearAcceleration
        +MultiplyBy(Time timeStep) LinearVelocity
        +ToSiUnit() double
        +ToKilometersTonnsHours() double
        +ToImperialUnit() double
        +ToSgsUnit() double
        +FromSiUnit(double value)$ LinearAcceleration
        +FromKilometersTonnsHours(double value)$ LinearAcceleration
        +FromImperialUnit(double value)$ LinearAcceleration
        +FromSgsUnit(double value)$ LinearAcceleration
    }
    class Force {
        -readonly double _value
        +operator+(Force other) Force
        +operator-(Force other) Force
        +operator<(Force other) bool
        +operator==(Force other) bool
        +ScaleBy(double multiplier) Force
        +DivideBy(Mass objectMass) LinearAcceleration
        +ToSiUnit() double
        +ToKilometersTonnsHours() double
        +ToImperialUnit() double
        +ToSgsUnit() double
        +FromSiUnit(double value)$ Force
        +FromKilometersTonnsHours(double value)$ Force
        +FromImperialUnit(double value)$ Force
        +FromSgsUnit(double value)$ Force
    }
    class Mass {
        -readonly double _value
        +operator+(Mass other) Mass
        +operator-(Mass other) Mass
        +operator<(Mass other) bool
        +operator==(Mass other) bool
        +ScaleBy(double multiplier) Mass
        +ToSiUnit() double
        +ToKilometersTonnsHours() double
        +ToImperialUnit() double
        +ToSgsUnit() double
        +FromSiUnit(double value)$ Mass
        +FromKilometersTonnsHours(double value)$ Mass
        +FromImperialUnit(double value)$ Mass
        +FromSgsUnit(double value)$ Mass
    }
    class Time {
        -readonly double _value
        +operator+(Time other) Time
        +operator-(Time other) Time
        +operator<(Time other) bool
        +operator==(Time other) bool
        +ScaleBy(double multiplier) Time
        +ToSiUnit() double
        +ToKilometersTonnsHours() double
        +ToImperialUnit() double
        +ToSgsUnit() double
        +ToMinutes() double
        +FromSiUnit(double value)$ Time
        +FromKilometersTonnsHours(double value)$ Time
        +FromImperialUnit(double value)$ Time
        +FromSgsUnit(double value)$ Time
        +FromMinutes(double value)$ Time
    }

    LinearAcceleration <--* MaterialPointSimulator
    LinearAcceleration <.. Force
    Time <.. LinearAcceleration
    Time <.. LinearVelocity
    Time <--* MaterialPointSimulator
    Coordinate <.. LinearVelocity
    Coordinate <.. MaterialPointSimulator
    Force <.. MaterialPointSimulator
    Mass <.. Force
    Mass <--* MaterialPointSimulator
    LinearVelocity <.. LinearAcceleration
    LinearVelocity <--* MaterialPointSimulator
```

#### Класс MaterialPointSimulator

Данный класс представляет симулятор движения модели тела "Материальная точка", размер которого игнорируется.
Основной класс подсистемы.
Передвигается по линейным законам с заданной точностью по времени, имеет массу и скорость.
К материальной точке может быть приложена равнодействующая сила.
Материальная точка имеет метод, возвращающий её перемещение за элементарный промежуток времени.
Материальная точка содержит метод получения скорости, ускорения и элементарного времени.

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
        +StartSimulation(IMovable movable) SimulationResult
    }
    class IMovable {
        <<interface>>
        +TryApplyForce(Force currentForce)* bool
        +DoElementaryMovement()* Coordinate
        +getVelocity()* LinearVelocity
        +getAcceleration()* LinearAcceleration
        +getElementaryTime()* Time
    }
    class IRoutePart {
        <<interface>>
        +SimulatePart(IMovable movable)* SimulationResult
    }
    class RouteBuilder {
        -List~IRoutePart~ _segments
        -Speed _endSpeedLimit
        +AddSegment(IRoutePart segment) RouteBuilder
        +setEndSpeedLimit(Speed endSpeedLimit) RouteBuilder
        +Build() Route
    }
    class Train {
        -MaterialPoint _point
        -readonly Force _maxForce
        +TryApplyForce(Force currentForce) bool
        +DoElementaryMovement() Coordinate
        +getVelocity() LinearVelocity
        +getAcceleration() LinearAcceleration
        +getElementaryTime() Time
    }
    class BasicSegment {
        -readonly Coordinate _length
        +SimulatePart(IMovable movable) SimulationResult
    }
    class ForceSegment {
        -readonly Coordinate _length
        -readonly Force _force
        +SimulatePart(IMovable movable) SimulationResult
    }
    class Station {
        -readonly LinearVelocity _speedLimit
        -redonly Time _waitingTime
        +SimulatePart(IMovable movable) SimulationResult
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

    IRoutePart <|.. BasicSegment
    IRoutePart <|.. ForceSegment
    IRoutePart <|.. Station
    IMovable <|.. Train
    IMovable <.. IRoutePart
    IMovable <.. Route
    SimulationResult <.. Route
    SimulationResult <.. IRoutePart
    Route *--> IRoutePart
    Route <.. RouteBuilder
    RouteBuilder *--> IRoutePart
    SimulationError *--> IErrorWriter
    SimulationResult <|-- SimulationSuccess
    SimulationResult <|-- SimulationError
    IErrorWriter <|.. SpeedLimitViolatedWriter
    IErrorWriter <|.. ForceLimitViolatedWriter
    IErrorWriter <|.. ObjectMovedBackwardsWriter
    IErrorWriter <|.. ObjectStoppedWriter
```

#### Класс Route

Класс Route представляет собой маршрут поездов и является основным классом подмодуля.
Содержит обобщенную коллекцию участков маршрута и ограничение скорости в конце.
Имеет метод симуляции, который проводит обобщенный двигающийся объект по маршруту.
Возвращает результат в виде ResultType-а (класса SimulationSuccess или SimulationError).

#### Класс RouteBuilder

Класс RouteBuilder представляет собой Builder для маршрутов.
Хранит в себе изменяемый список участков маршрута и ограничение скорости в конце.
Имеет метод добавления участка маршрута, добавления ограничения скорости и создания маршрута.

#### Класс IMovable

Класс IMovable представляет собой интерфейс для объектов, которые могут двигаться по маршруту.
Имеет метод попытки приложения силы, который должен поменять параметры объекта и вернуть успех или неудачу.
Имеет метод получения скорости, ускорения, элементарного времени и пути.

#### Класс Train

Класс Train представляет собой поезд, который может двигаться по маршруту.
Содержит материальную точку, которая представляет модель движения поезда, а также информацию о максимальной силе,
которую можно приложить.
Имеет метод попытки приложения силы, который должен поменять параметры объекта и вернуть успех или неудачу.
Имеет метод получения скорости, ускорения, элементарного времени и пути.

#### Класс IRoutePart

Класс IRoutePart представляет собой интерфейс для участков маршрута.
Имеет метод прохождения обобщенным движущимся объектом с результатом вида SimulationResult.

#### Класс BasicSegment

Класс BasicSegment представляет собой обычный участок маршрута.
Характеризуется протяженностью.

#### Класс ForceSegment

Класс ForceSegment представляет собой силовой участок маршрута.
Характеризуется протяженностью и действующей силой.

#### Класс Station

Класс Station представляет собой станцию маршрута.
Характеризуется лимитом скорости и временем ожидания.

#### Класс SimulationResult

Класс SimulationResult представляет собой абстрактный результат симуляции.
Должен быть спроектирован так, чтобы к нему нельзя было добавить наследников.

#### Класс SimulationSuccess

Класс SimulationSuccess представляет собой успешный результат симуляции.
Хранит время прохождения маршрута, может возвращать его.

#### Класс SimulationError

Класс SimulationError представляет собой ошибочный результат симуляции.
Хранит ошибку, которая была выдана, может возвращать ее.

#### Класс IErrorWriter

Класс IErrorWriter представляет собой интерфейс для передачи ошибок.
Имеет метод, возвращающий строку с описанием.

#### Класс SpeedLimitViolatedWriter

Класс SpeedLimitViolatedWriter представляет ошибку превышения скорости.
Содержит строку с описанием ошибки, может возвращать ее.

#### Класс ForceLimitViolatedWriter

Класс ForceLimitViolatedWriter представляет ошибку превышения максимальной силы, приложенной к поезду.
Содержит строку с описанием ошибки, может возвращать ее.

#### Класс ObjectMovedBackwardsWriter

Класс ObjectMovedBackwardsWriter представляет ошибку перемещения объекта назад в процессе симуляции.
Содержит строку с описанием ошибки, может возвращать ее.

#### Класс ObjectStoppedWriter

Класс ObjectStoppedWriter представляет ошибку остановки объекта в процессе симуляции.
Содержит строку с описанием ошибки, может возвращать ее.
