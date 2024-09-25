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

#### UML-диаграмма подмодуля "Physics"


#### UML-диаграмма
```mermaid
---
title: Diagram of the module ArgParser
---
%%{
  init: {
    'theme': 'base',
    'classDiagram': { 'curve': 'linear' },
  }
}%%
classDiagram
    direction TB
    note for AbsoluteValue "Base class for non-negative scalar values"
    note for ValueProjection "Base class for projections of vector values"
    class MaterialPoint {
        -Mass ObjectMass
        -Force MaximalForce
        -LinearVelocity Velocity
        -LinearAcceleration Acceleration
        -updateVelocity(Time TimeStep) void
        +applyForce(Force CurrentForce) void
        +deltaPositionForTime(Time TimeStep) Coordinate
        +getVelocity() LinearVelocity
    }
    class AbsoluteValue {
        <<abstract>>
        -const double Value
        +operator+(double Other) AbsoluteValue
        +operator-(double Other) AbsoluteValue
        +operator*(double Other) AbsoluteValue
        +operator/(double Other) AbsoluteValue
        +operator+(AbsoluteValue Other) AbsoluteValue
        +operator-(AbsoluteValue Other) AbsoluteValue
        +operator<(AbsoluteValue Other) AbsoluteValue
        +toSiUnit()* double
        +toKilometersTonnsHours()* double
        +toImperialUnit()* double
        +toSgsUnit()* double
    }
    class ValueProjection {
        <<abstract>>
        -const double Value
        +operator+(double Other) ValueProjection
        +operator-(double Other) ValueProjection
        +operator*(double Other) ValueProjection
        +operator/(double Other) ValueProjection
        +operator+(ValueProjection Other) ValueProjection
        +operator-(ValueProjection Other) ValueProjection
        +operator<(ValueProjection Other) ValueProjection
        +toSiUnit()* double
        +toKilometersTonnsHours()* double
        +toImperialUnit()* double
        +toSgsUnit()* double
    }
    class Coordinate {
        +toSiUnit() double
        +toKilometersTonnsHours() double
        +toImperialUnit() double
        +toSgsUnit() double
        +fromSiUnit(double Value)$ Coordinate
        +fromKilometersTonnsHours(double Value)$ Coordinate
        +fromImperialUnit(double Value)$ Coordinate
        +fromSgsUnit(double Value)$ Coordinate
    }
    class LinearVelocity {
        +operator*(Time TimeStep) Coordinate
        +toSiUnit() double
        +toKilometersTonnsHours() double
        +toImperialUnit() double
        +toSgsUnit() double
        +fromSiUnit(double Value)$ LinearVelocity
        +fromKilometersTonnsHours(double Value)$ LinearVelocity
        +fromImperialUnit(double Value)$ LinearVelocity
        +fromSgsUnit(double Value)$ LinearVelocity
    }
    class LinearAcceleration {
        +operator*(Time TimeStep) LinearVelocity
        +toSiUnit() double
        +toKilometersTonnsHours() double
        +toImperialUnit() double
        +toSgsUnit() double
        +fromSiUnit(double Value)$ LinearAcceleration
        +fromKilometersTonnsHours(double Value)$ LinearAcceleration
        +fromImperialUnit(double Value)$ LinearAcceleration
        +fromSgsUnit(double Value)$ LinearAcceleration
    }
    class Force {
        +operator/(Mass Other) LinearAcceleration
        +toSiUnit() double
        +toKilometersTonnsHours() double
        +toImperialUnit() double
        +toSgsUnit() double
        +fromSiUnit(double Value)$ Force
        +fromKilometersTonnsHours(double Value)$ Force
        +fromImperialUnit(double Value)$ Force
        +fromSgsUnit(double Value)$ Force
    }
    class Mass {
        +toSiUnit() double
        +toKilometersTonnsHours() double
        +toImperialUnit() double
        +toSgsUnit() double
        +fromSiUnit(double Value)$ Mass
        +fromKilometersTonnsHours(double Value)$ Mass
        +fromImperialUnit(double Value)$ Mass
        +fromSgsUnit(double Value)$ Mass
    }
    class Time {
        +toSiUnit() double
        +toKilometersTonnsHours() double
        +toImperialUnit() double
        +toSgsUnit() double
        +toMinutes() double
        +fromSiUnit(double Value)$ Time
        +fromKilometersTonnsHours(double Value)$ Time
        +fromImperialUnit(double Value)$ Time
        +fromSgsUnit(double Value)$ Time
        +fromMinutes(double Value)$ Time
    }

    AbsoluteValue <|.. Mass
    AbsoluteValue <|.. Time
    ValueProjection <|.. Coordinate
    ValueProjection <|.. LinearVelocity
    ValueProjection <|.. LinearAcceleration
    ValueProjection <|.. Force
    MaterialPoint *-- LinearVelocity
    MaterialPoint *-- LinearAcceleration
    MaterialPoint *-- Force
    MaterialPoint *-- Mass
    Coordinate <.. MaterialPoint
    Time <.. MaterialPoint
    Mass <.. Force
    LinearAcceleration <.. Force
    LinearVelocity <.. LinearAcceleration
    Time <.. LinearAcceleration
    Coordinate <.. LinearVelocity
    Time <.. LinearVelocity
```

Этот подмодуль представляет собой набор классов и связей между ними, 
которые выполняют расчёт физических параметров объектов симуляции.
