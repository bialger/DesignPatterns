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
        -LinearVelocity Velocity
        -LinearAcceleration Acceleration
        -updateVelocity(Time TimeStep) void
        +applyForce(Force CurrentForce) void
        +deltaPositionForTime(Time TimeStep) Coordinate
        +getVelocity() LinearVelocity
    }
    class Coordinate {
        -readonly double _value
        +operator+(Coordinate Other) Coordinate
        +operator-(Coordinate Other) Coordinate
        +operator<(Coordinate Other) bool
        +operator==(Coordinate Other) bool
        +ScaleBy(double Multiplier) Coordinate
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
        -readonly double _value
        +operator+(LinearVelocity Other) LinearVelocity
        +operator-(LinearVelocity Other) LinearVelocity
        +operator<(LinearVelocity Other) bool
        +operator==(LinearVelocity Other) bool
        +ScaleBy(double Multiplier) LinearVelocity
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
        -readonly double _value
        +operator+(LinearAcceleration Other) LinearAcceleration
        +operator-(LinearAcceleration Other) LinearAcceleration
        +operator<(LinearAcceleration Other) bool
        +operator==(LinearAcceleration Other) bool
        +ScaleBy(double Multiplier) LinearAcceleration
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
        -readonly double _value
        +operator+(Force Other) Force
        +operator-(Force Other) Force
        +operator<(Force Other) bool
        +operator==(Force Other) bool
        +ScaleBy(double Multiplier) Force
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
        -readonly double _value
        +operator+(Mass Other) Mass
        +operator-(Mass Other) Mass
        +operator<(Mass Other) bool
        +operator==(Mass Other) bool
        +ScaleBy(double Multiplier) Mass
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
        -readonly double _value
        +operator+(Time Other) Time
        +operator-(Time Other) Time
        +operator<(Time Other) bool
        +operator==(Time Other) bool
        +ScaleBy(double Multiplier) Time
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

    MaterialPoint <--* Mass
    MaterialPoint <--* LinearAcceleration
    MaterialPoint <--* LinearVelocity
    Time <.. LinearAcceleration
    Time <.. LinearVelocity
    Time <.. MaterialPoint
    Coordinate <.. MaterialPoint
    Coordinate <.. LinearVelocity
    Force <-- MaterialPoint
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
