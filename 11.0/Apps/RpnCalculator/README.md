---
name: .NET MAUI - RPN Calculator
description: An RPN (Reverse Polish Notation) calculator allows numbers and operations to be entered without parentheses or an equal key. RPN (also called...
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: rpncalculator
---

# RPN Calculator

This sample builds an RPN (Reverse Polish Notation) calculator with .NET Multi-platform App UI (.NET MAUI), and shows how to connect the keys to a view model with data bindings and commands. An RPN calculator allows numbers and operations to be entered without parentheses or an equal key.

![RPN Calculator on iOS, in portrait and landscape, in the light theme on the left and the dark theme on the right](images/rpncalculator.png)

## How RPN works

RPN (also called postfix notation) is described in the Wikipedia article [**Reverse Polish notation**](https://en.wikipedia.org/wiki/Reverse_Polish_notation).

RPN is based on a stack. Numbers are pushed on the stack by pressing the ENTER key. Unary operations (such as **log** and **sin**) pop a number from the stack, apply the operation, and push the result back on the stack. Binary operations (such as **+** and **/**) pop two numbers from the stack, perform the operation, and push the result on the stack.

To perform the calculation

5 &#x00D7; (3 + 4) &#x2013; 2

press the following keys:

5 ENTER 3 ENTER 4 ENTER + &#x00D7; 2 ENTER &#x2013;

The + operation adds 3 and 4, the times operation multiplies 5 and that result, and the minus operation subtracts 2 from that result.

## What's in the sample

- **Calculator logic**: The calculator logic is encapsulated in the **RpnCalculatorViewModel.cs** file. The view model implements `INotifyPropertyChanged` and exposes `ICommand` properties, such as `DigitCommand`, `EnterCommand`, `UnaryOperation`, and `BinaryOperation`.
- **Data bindings and commands**: The XAML file and the view model are linked through XAML-based data bindings. Each key binds its `Command` property, and where needed its `CommandParameter` property, to the view model.
- **Portrait and landscape layouts**: The layout of the keys appears twice in the **MainPage.xaml** file, separately for portrait mode and landscape mode. The **MainPage.xaml.cs** code-behind file switches between these two layouts based on the relative width and height of the page.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `RpnCalculator.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build RpnCalculator/RpnCalculator.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes. Each kind of key (digits, operators, ENTER, and clear keys) has its own style.
- The app uses the [Share Tech Mono](https://fonts.google.com/specimen/Share+Tech+Mono) and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License). Their license files are in `Resources/Fonts`.

## Learn more

- [Data binding](https://learn.microsoft.com/dotnet/maui/fundamentals/data-binding/)
- [Commanding](https://learn.microsoft.com/dotnet/maui/fundamentals/data-binding/commanding)
