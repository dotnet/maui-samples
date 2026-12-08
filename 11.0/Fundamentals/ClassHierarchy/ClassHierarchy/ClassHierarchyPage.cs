using System.Reflection;
using Microsoft.Maui.Controls.Shapes;

namespace ClassHierarchy;

class ClassHierarchyPage : ContentPage
{
    private Assembly mauiAssembly;
    private List<TypeInformation> classList = new List<TypeInformation>();
    private HashSet<string> addedTypeNames = new HashSet<string>();
    private StackLayout stackLayout;

    public ClassHierarchyPage()
    {
        void AddWithoutDuplicates(Type type)
        {
            string displayName = GetDisplayName(type);
            
            if (!addedTypeNames.Contains(displayName))
            {
                classList.Add(new TypeInformation(type));
                addedTypeNames.Add(displayName);
            }
        }

        // Get MAUI assembly.
        mauiAssembly = typeof(View).GetTypeInfo().Assembly;

        // Loop through all the types.
        foreach (Type type in mauiAssembly.ExportedTypes)
        {
            TypeInfo typeInfo = type.GetTypeInfo();

            // Public types only but exclude interfaces
            if (typeInfo.IsPublic && !typeInfo.IsInterface)
            {
                // Use the local function to add without duplicates
                AddWithoutDuplicates(type);
            }
        }

        // Ensure that all classes have a base type in the list.
        //  (i.e., add Attribute, ValueType, Enum, EventArgs, etc.)
        int index = 0;

        // Watch out! Loops through expanding classList!
        do
        {
            // Get a child type from the list.
            TypeInformation childType = classList[index];

            if (childType.Type != typeof(Object))
            {
                bool hasBaseType = false;

                // Loop through the list looking for a base type.
                foreach (TypeInformation parentType in classList)
                {
                    if (childType.IsDerivedDirectlyFrom(parentType.Type))
                        hasBaseType = true;
                }

                // If there's no base type, add it (but check if it already exists first).
                if (!hasBaseType &&
                    childType.BaseType != typeof(Object))
                {
                    // Use the local function to add without duplicates
                    AddWithoutDuplicates(childType.BaseType);
                }
            }
            index++;
        }
        while (index < classList.Count);

        // Now sort the list.
        classList.Sort((t1, t2) =>
        {
            return string.Compare(t1.Type.Name, t2.Type.Name);
        });

        // Start the display with System.Object.
        ClassAndSubclasses rootClass =
            new ClassAndSubclasses(typeof(Object));

        // Recursive method to build the hierarchy tree.
        AddChildrenToParent(rootClass, classList);

        // Create the StackLayout for displaying the list.
        stackLayout = new StackLayout
        {
            Spacing = 6,
            Padding = new Thickness(20, 16)
        };

        // Recursive method for adding items to StackLayout.
        AddItemToStackLayout(rootClass, 0);

        // Put the StackLayout in a ScrollView.
        ScrollView scrollView = new ScrollView
        {
            Content = stackLayout
        };

        // Show a header above the list, and the list in a rounded surface.
        Title = "Class hierarchy";

        Grid grid = new Grid
        {
            Style = AppResources.Style("DemoLayout"),
            // Keep the header out of the status bar and notch area.
            SafeAreaEdges = SafeAreaEdges.Container,
            Padding = new Thickness(20, 16, 20, 24),
            RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star) }
        };
        grid.Add(CreateHeader(stackLayout.Children.Count));
        grid.Add(new Border
        {
            Style = AppResources.Style("ListSurface"),
            Content = scrollView
        }, 0, 1);

        this.Content = grid;
    }

    View CreateHeader(int typeCount)
    {
        Label titleLabel = new Label { Text = "Class hierarchy", Style = AppResources.Style("Title1") };
        SemanticProperties.SetHeadingLevel(titleLabel, SemanticHeadingLevel.Level1);

        // A legend that uses the same colors as the list items.
        Label abstractLegend = new Label { Text = "Abstract or static classes", FontSize = 13 };
        SetAbstractStyle(abstractLegend);

        // FlexLayout wraps the type count to a new line on narrow screens.
        FlexLayout legend = new FlexLayout
        {
            Wrap = Microsoft.Maui.Layouts.FlexWrap.Wrap,
            AlignItems = Microsoft.Maui.Layouts.FlexAlignItems.Center,
            Margin = new Thickness(0, 6, 0, 0)
        };
        legend.Add(CreateLegendPill(abstractLegend));
        legend.Add(CreateLegendPill(new Label { Text = "Other types", FontSize = 13 }));
        legend.Add(new Label
        {
            Text = $"{typeCount} types",
            Style = AppResources.Style("Caption"),
            Margin = new Thickness(4, 4, 0, 4)
        });

        return new VerticalStackLayout
        {
            Style = AppResources.Style("DemoHeader"),
            Children =
            {
                new Label { Text = ".NET MAUI · Reflection", Style = AppResources.Style("Eyebrow") },
                titleLabel,
                new Label
                {
                    Text = "The public top-level types in Microsoft.Maui.Controls, each indented under its base class. Abstract and static classes, which you can't create, are highlighted.",
                    Style = AppResources.Style("Lead")
                },
                legend
            }
        };
    }

    static Border CreateLegendPill(Label label)
    {
        Border pill = new Border
        {
            Padding = new Thickness(12, 5),
            Margin = new Thickness(0, 4, 8, 4),
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle { CornerRadius = 14 },
            Content = label
        };
        pill.SetAppTheme<Brush>(Border.StrokeProperty,
            new SolidColorBrush(AppResources.Color("OutlineLight")),
            new SolidColorBrush(AppResources.Color("OutlineDark")));
        pill.SetAppTheme<Brush>(Border.BackgroundProperty,
            new SolidColorBrush(AppResources.Color("SurfaceLight")),
            new SolidColorBrush(AppResources.Color("SurfaceDark")));
        return pill;
    }

    static void SetAbstractStyle(Label label)
    {
        label.FontFamily = "InterSemiBold";
        label.SetAppThemeColor(Label.TextColorProperty,
            AppResources.Color("PrimaryLight"), AppResources.Color("PrimaryDark"));
    }

    void AddChildrenToParent(ClassAndSubclasses parentClass,
                             List<TypeInformation> classList)
    {
        foreach (TypeInformation typeInformation in classList)
        {
            if (typeInformation.IsDerivedDirectlyFrom(parentClass.Type))
            {
                ClassAndSubclasses subClass =
                    new ClassAndSubclasses(typeInformation.Type);
                parentClass.Subclasses.Add(subClass);
                AddChildrenToParent(subClass, classList);
            }
        }
    }

    void AddItemToStackLayout(ClassAndSubclasses parentClass,
                              int level)
    {
        // Use GetDisplayName method for consistent naming
        string name = GetDisplayName(parentClass.Type);

        // Create Label and add to StackLayout.
        // The Margin indents each class under its base class.
        Label label = new Label
        {
            Text = name,
            FontSize = 15,
            Margin = new Thickness(20 * level, 0, 0, 0)
        };

        // Abstract classes (including static classes, which are abstract and sealed) are shown in the app's primary color.
        if (parentClass.Type.GetTypeInfo().IsAbstract)
            SetAbstractStyle(label);

        stackLayout.Children.Add(label);

        // Now display nested types.
        foreach (ClassAndSubclasses subclass in parentClass.Subclasses)
            AddItemToStackLayout(subclass, level + 1);
    }

    private string GetDisplayName(Type type)
    {
        string name = type.Name;
        TypeInfo typeInfo = type.GetTypeInfo();

        if (!string.IsNullOrEmpty(type.FullName)
            && typeInfo.Assembly != mauiAssembly)
        {
            name = type.FullName;
        }

        // If generic, display angle brackets and parameters.
        if (typeInfo.IsGenericType)
        {
            Type[] parameters = typeInfo.GenericTypeParameters;
            name = name.Substring(0, name.Length - 2);
            name += "<";

            for (int i = 0; i < parameters.Length; i++)
            {
                name += parameters[i].Name;
                if (i < parameters.Length - 1)
                    name += ", ";
            }
            name += ">";
        }

        return name;
    }
}
