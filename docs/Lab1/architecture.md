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

```mermaid
---
title: Diagram of the module ArgParser
---
%%{
  init: {
    'theme': 'base',
    'classDiagram': { 'curve': 'catmullRom' },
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
        +operator+(AbsoluteValue Other) AbsoluteValue
        +operator-(AbsoluteValue Other) AbsoluteValue
        +operator<(AbsoluteValue Other) bool
        +operator==(AbsoluteValue Other) bool
        +ScaleBy(double Multiplier) AbsoluteValue
        +toSiUnit()* double
        +toKilometersTonnsHours()* double
        +toImperialUnit()* double
        +toSgsUnit()* double
    }
    class ValueProjection {
        <<abstract>>
        -const double Value
        +operator+(ValueProjection Other) ValueProjection
        +operator-(ValueProjection Other) ValueProjection
        +operator<(ValueProjection Other) bool
        +operator==(ValueProjection Other) bool
        +ScaleBy(double Multiplier) ValueProjection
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
        +MultiplyBy(Time TimeStep) Coordinate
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
        +MultiplyBy(Time TimeStep) LinearVelocity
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
        +DivideBy(Mass Other) LinearAcceleration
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
    MaterialPoint <--* Mass
    MaterialPoint <--* LinearAcceleration
    MaterialPoint <--* LinearVelocity
    Coordinate <.. MaterialPoint
    Coordinate <.. LinearVelocity
    Time <.. LinearAcceleration
    Time <.. LinearVelocity
    Time <.. MaterialPoint
    Force <-- MaterialPoint
    Mass <.. Force
    LinearAcceleration <.. Force
    LinearVelocity <.. LinearAcceleration
```

Этот подмодуль представляет собой набор классов и связей между ними,
которые выполняют расчёт физических параметров объектов симуляции.

#### Класс MaterialPoint

Данный класс представляет модель тела "Материальная точка", размер которого игнорируется.
Основной класс подсистемы.
Передвигается по линейным законам, имеет массу и скорость.
К материальной точке может быть приложена равнодействующая сила.
Материальная точка имеет метод, возвращающий её перемещение за указанный отрезок времени.
Материальная точка содержит метод получения скорости.

#### Класс AbsoluteValue

Данный класс представляет абстрактную модель абсолютного значения любого типа, то есть неотрицательное число.
При создании объекта производится валидность входных данных, при не-валидности выбрасывается исключение.
Абсолютное значение можно складывать или вычитать, сравнивать с другим абсолютным значением и домножать на число.
Содержит виртуальные методы перевода величины в систему [СИ](https://ru.wikipedia.org/wiki/Международная_система_единиц),
[СГС](https://ru.wikipedia.org/wiki/СГС), Имперскую систему мер и в систему "Километры, тонны, часы".

#### Класс ValueProjection

Данный класс представляет проекцию векторной величины любого типа.
Содержит те же методы, что и класс AbsoluteValue.

#### Класс Coordinate

Данный класс представляет координату объекта, то есть проекцию радиус-вектора объекта на некую ось.
Значение хранится в метрах.
Содержит методы перевода величины в указанные системы величин, 
а также статические методы конструкции объекта из них.
Единицы измерения:
* Метры — СИ
* Сантиметры — СГС
* Мили (сухопутные) — Имперская система мер
* Километры — Километры, тонны, часы

#### Класс Time

Данный класс представляет значения времени как абсолютной величины.
Значение хранится в секундах.
Содержит методы перевода величины в указанные системы величин,
а также статические методы конструкции объекта из них.
Единицы измерения:
* Секунды — СИ, СГС
* Минуты — вне системы
* Часы — Имперская система мер, Километры, тонны, часы

#### Класс Mass

Данный класс представляет значения массы как абсолютной величины.
Значение хранится в килограммах.
Содержит методы перевода величины в указанные системы величин,
а также статические методы конструкции объекта из них.
Единицы измерения:
* Килограммы — СИ
* Граммы — СГС
* Фунты (британские) — Имперская система мер
* Тонны — Километры, тонны, часы

#### Класс LinearVelocity
Данный класс представляет линейную скорость объекта, то есть проекцию вектора скорости объекта на некую ось.
Значение хранится в метрах за секунду.
Содержит метод умножения на время, 
возвращающий изменение координаты за указанный промежуток времени при данной скорости.
Содержит методы перевода величины в указанные системы величин,
а также статические методы конструкции объекта из них.
Единицы измерения:
* Метры за секунду — СИ
* Сантиметры за секунду — СГС
* Мили за час — Имперская система мер
* Километры за час — Километры, тонны, часы

#### Класс LinearAcceleration

Данный класс представляет линейное ускорение объекта, то есть проекцию вектора ускорения объекта на некую ось.
Значение хранится в метрах за секунду в квадрате.
Содержит метод умножения на время, возвращающий изменение скорости за указанный промежуток времени при данном ускорении.
Содержит методы перевода величины в указанные системы величин,
а также статические методы конструкции объекта из них.
Единицы измерения:
* Метры за секунду в квадрате — СИ
* Сантиметры за секунду в квадрате — СГС
* Мили за час в квадрате — Имперская система мер
* Километры за час в квадрате — Километры, тонны, часы

#### Класс Force
Данный класс представляет силу, действующую на объект как проекцию вектора силы на некую ось.
Значение хранится в Ньютонах.
Содержит метод деления на массу, возвращающий линейное ускорение тела указанной массы при условии того, 
что данная сила является равнодействующей.
Содержит методы перевода величины в указанные системы величин,
а также статические методы конструкции объекта из них.
Единицы измерения:
* Ньютоны — СИ
* Дина — СГС
* Фунты на мили за час в квадрате — Имперская система мер
* Тонны на километры за час в квадрате — Километры, тонны, часы
