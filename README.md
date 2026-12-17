# Excel Clone

A small terminal-based spreadsheet application written in C#.

Live demo in the browser: https://bj0594.github.io/Excel-Clone/

The project was created as a practical way to explore generic classes, generic collections, interfaces, type detection, and object-oriented design. A separate xUnit test project was later added to test the generic `Container<T>` implementation from the assignment.

## Features

- Create a table with a custom number of columns and rows
- Navigate with the arrow keys
- Edit cells and headers
- Use `Enter` to edit and `Backspace` to remove characters
- Automatically detect `string`, `int`, `double`, `bool`, and `DateTime`
- Determine the dominant type of each column
- Sort complete rows based on a column
- Calculate `Sum` for numeric columns
- Keep empty cells at the bottom when sorting
- Show different operations depending on the detected column type

## Planning and Design

The project was planned around separation of responsibilities. `Table` and `Row` handle the spreadsheet structure, `Cell<T>` handles strongly typed cell values, `ICell` provides a common cell contract, and separate areas of the project handle input, data handling, operations, and rendering.

The generic `Container<T>` and `IContainer<T>` were created as a separate part of the project to explore generic classes, generic collections, and interfaces in a more isolated example.

The project uses a solution file to contain both the application and its xUnit test project.

The project is organized as follows:

```text
ExcelClone/
├── Data/
│   ├── CellFactory.cs
│   └── ValueFormatter.cs
├── Input/
│   ├── CellEditor.cs
│   ├── EditResult.cs
│   ├── TableEditor.cs
│   └── TableSetup.cs
├── Models/
│   ├── Cell.cs
│   ├── Container.cs
│   ├── DetectedType.cs
│   ├── ICell.cs
│   ├── IContainer.cs
│   ├── Row.cs
│   ├── Table.cs
│   ├── TableSize.cs
│   └── TypeProfile.cs
├── Io/
│   ├── BrowserKeys.cs
│   ├── BufferTerminal.cs
│   ├── ITerminal.cs
│   ├── SystemTerminal.cs
│   ├── Terminal.cs
│   └── TerminalSegment.cs
├── Operations/
│   └── OperationExecutor.cs
├── Rendering/
│   ├── OperationRenderer.cs
│   └── TableRenderer.cs
├── ExcelClone.Tests/
│   ├── BrowserKeysTests.cs
│   ├── BufferTerminalTests.cs
│   ├── ContainerTests.cs
│   ├── ExcelCloneAppTests.cs
│   ├── README.md
│   └── ExcelClone.Tests.csproj
├── ExcelClone.Web/
│   ├── Components/TerminalView.razor
│   ├── Pages/Home.razor
│   └── wwwroot/
├── ExcelClone.Web.Tests/
│   ├── HomeTests.cs
│   └── TerminalViewTests.cs
├── Properties/
│   └── AssemblyInfo.cs
├── ExcelClone.csproj
├── ExcelClone.slnx
├── ExcelCloneApp.cs
├── Program.cs
└── README.md
```

The goal was to keep each part of the application focused on one responsibility instead of placing the entire program in `Program.cs`.

## Generics

The main generic class is `Cell<T>`:

```csharp
internal sealed class Cell<T> : ICell
    where T : IComparable<T>
```

`T` represents the type of value stored in the cell. The same implementation can therefore be reused with:

```csharp
Cell<string>
Cell<int>
Cell<double>
Cell<bool>
Cell<DateTime>
```

The `where T : IComparable<T>` constraint demonstrates a generic constraint and ensures that the type used with `Cell<T>` supports comparison.

The project also contains a separate generic `Container<T>`:

```csharp
internal sealed class Container<T> : IContainer<T>
```

`Container<T>` stores values using `List<T>` and provides `Add`, `Get`, `Remove`, and `Clear`.

This demonstrates how one generic implementation can work with different data types without creating separate container classes.

## Interfaces

`ICell` defines the common contract for spreadsheet cells.

This allows the rest of the application to work with different `Cell<T>` instances through one abstraction without needing to know their concrete generic type.

`IContainer<T>` defines the contract implemented by `Container<T>`.

Using interfaces separates expected behaviour from implementation and makes alternative implementations possible without changing the code that depends on the contract.

## Type Detection

When a value is committed, `CellFactory` attempts to convert the input into a suitable C# type.

```text
42          → int
42.5        → double
true        → bool
13.04.1965  → DateTime
Alice       → string
```

Dates can be entered using:

```text
dd.MM.yyyy
```

The displayed format may differ from the input format, but the value remains stored internally as a `DateTime`.

`TypeProfile` analyses the current non-empty values in a column. The type occurring most often becomes the dominant type used by the operation block.

If two or more types occur equally often, the type that appears first in the column wins the tie.

For example:

```text
Alice
10
Bob
```

results in `String` because strings occur twice.

## Operations

Available operations depend on the dominant type of the selected column.

Numeric columns:

```text
Low → High
High → Low
Sum
```

String columns:

```text
A → Z
Z → A
```

Date columns:

```text
Old → New
New → Old
```

Boolean columns:

```text
True first
False first
```

Sorting moves complete rows instead of individual cells, keeping values from different columns associated with the same row.

Empty cells are always placed at the bottom.

## Why This Approach

The spreadsheet provides a practical context for the generic and interface concepts from the assignment.

`Cell<T>` avoids creating separate cell classes for every supported data type, while `ICell` allows those different generic instances to be handled through one common contract.

`Container<T>` demonstrates how the same generic implementation can work with different types while using `List<T>` internally.

The same principles could later be applied to API models, database repositories, validation systems, or other collections of strongly typed objects.

## Use in a Larger Application

I expect `Container<T>` could be useful in a larger application as a reusable way to store and manage different kinds of objects without creating a separate container for every type.

For example, the same implementation could be used with API models, database entities, game objects, or other domain objects. `IContainer<T>` would allow the rest of the application to depend on the contract rather than the concrete container implementation.

`Cell<T>` could similarly be part of a larger data-processing system where values of different types need to be stored and handled consistently.

## Live Demo in the Browser

The same program runs in the browser at https://bj0594.github.io/Excel-Clone/, published by `.github/workflows/pages.yml` on every push.

A browser has no console, and it cannot stop and wait for a key the way `Console.ReadKey` does. The program therefore writes to `Terminal` instead of `Console`:

- `ITerminal` has what the program needs from a terminal: the same as `Console`, except that reading a key is async (`ReadKeyAsync`).
- `Terminal` is used like `Console`, and passes everything on to `Terminal.Current`.
- In the terminal, `Program` sets `Terminal.Current` to `SystemTerminal`, which is the real console.
- In the browser, the page sets it to `BufferTerminal`, which keeps the screen in memory. `TerminalView` shows it, and sends the keys from the keyboard to it through `BrowserKeys`.

`ExcelClone.Web` does not copy the program. Its project file includes the same source files as the terminal application, except `Program.cs` and `SystemTerminal`. On a touch screen, the page shows buttons for the arrow keys, `Enter`, `Esc` and `Backspace`, and a text field for typing. Inside another page on a phone (the window on the portfolio site), they are left out: there the demo is only a preview, and a tap opens it on its own. Held sideways, the keys and the text field go to the right of the screen, and a script in `index.html` sets the text size, so the whole screen of the program fits beside them, also a big table. Held upright, the keys stay at the bottom of the screen, and a line under them says that the text gets bigger sideways.

While the terminal has focus, the arrow keys, space and the page keys only go to the program, so they do not scroll the page around it, or the portfolio page around the window. A small script in `index.html` does this, so it has no .NET test. Click outside the terminal to use the keys on the page again.

To run the demo locally:

```bash
dotnet run --project ExcelClone.Web
```

## Testing

The project contains a separate xUnit test project in `ExcelClone.Tests`.

The tests in `ExcelClone.Tests` cover `Container<T>` and its `IContainer<T>` contract, the screen in memory (`BufferTerminal`), the keys from the browser (`BrowserKeys`), and the program itself run against a `BufferTerminal` (`ExcelCloneAppTests`).

`ExcelClone.Web.Tests` tests the page with bUnit: the lines, colours and cursor on the screen, the keyboard, the buttons and text field on a touch screen, and that the page starts the program.

The tests use Arrange–Act–Assert and data-driven testing with `[Theory]` and `[InlineData]`.

To run all tests from the solution root:

```bash
dotnet test ExcelClone.slnx
```

More information about the test design and coverage can be found in `ExcelClone.Tests/README.md`.

## Technologies

- C#
- .NET
- Console application
- Blazor WebAssembly
- bUnit
- GitHub Actions and GitHub Pages
- Generics
- Generic collections
- Interfaces
- xUnit
- Object-oriented programming

## Assignment

This project was created as part of an assignment focused on generic types and generic classes, followed by a second assignment focused on unit testing with xUnit.

It demonstrates:

- A custom generic class using `T`
- Generic collections using `List<T>`
- A generic constraint using `where T : IComparable<T>`
- Interfaces and implementations
- Reusing the same generic implementation with multiple data types
- Unit testing with xUnit
- Arrange–Act–Assert
- Data-driven tests with `[Theory]` and `[InlineData]`

The spreadsheet functionality provides a practical context for these concepts instead of keeping the generic examples isolated from the rest of the application.