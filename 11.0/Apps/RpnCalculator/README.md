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

An RPN (Reverse Polish Notation) calculator allows numbers and operations to be entered without parentheses or an equal key. RPN (also called postfix notation) is described in the Wikipedia article [**Reverse Polish notation**](https://en.wikipedia.org/wiki/Reverse_Polish_notation). This sample demonstrates how to build an RPN calculator using .NET MAUI. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/rpncalculator-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/rpncalculator-light.png">
  <img alt="RPN Calculator on iOS, in portrait and landscape" src="images/rpncalculator-light.png">
</picture>

RPN is based on a stack. Numbers are pushed on the stack by pressing the ENTER key. Unary operations (such as **log** and **sin**) pop a number from the stack, apply the operation, and push the result back on the stack. Binary operations (such as **+** and **/**) pop two numbers from the stack, perform the operation, and push the result on the stack.

To perform the calculation

5 &#x00D7; (3 + 4) &#x2013; 2

press the following keys:

5 ENTER 3 ENTER 4 ENTER + &#x00D7; 2 ENTER &#x2013;

The + operation adds 3 and 4, the times operation multiplies 5 and that result, and the minus operation subtracts 2 from that result.

The layout of the keys appears twice in the **MainPage.xaml** file, separately for portrait mode and landscape mode. The **MainPage.xaml.cs** code-behind file switches between these two layouts based on the relative width and height of the page.

The calculator logic is encapsulated in the **RpnCalculatorViewModel.cs** file. The XAML file and the ViewModel are linked through XAML-based data bindings, which are described in [Data binding](https://learn.microsoft.com/dotnet/maui/fundamentals/data-binding/), and particularly in [Commanding](https://learn.microsoft.com/dotnet/maui/fundamentals/data-binding/commanding).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark themes. Each kind of key (digits, operators, ENTER, and clear keys) has its own style.
- The app uses the [Share Tech Mono](https://fonts.google.com/specimen/Share+Tech+Mono) and [Inter](https://rsms.me/inter/) typefaces (SIL Open Font License). Their license files are in `Resources/Fonts`.
