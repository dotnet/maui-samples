using System.Reflection;
using Microsoft.Maui.Handlers;
using Android.Content.Res;
using Android.Widget;
using AppCompatAlertDialog = AndroidX.AppCompat.App.AlertDialog;
using MauiPicker = Microsoft.Maui.Platform.MauiPicker;
using PickerDemo.Control;
using Microsoft.Maui.Platform;
using AndroidView = Android.Views.View;
using AndroidViewGroup = Android.Views.ViewGroup;

namespace PickerDemo.Handlers;

public partial class CustomPickerHandler : PickerHandler
{
    // TODO: To avoid using reflection code, the _dialog variable should be exposed as protected in the PickerHandler.Android. 
    private FieldInfo? _dialogFieldInfo;

    protected override void ConnectHandler(MauiPicker platformView)
    {
        base.ConnectHandler(platformView);

        // Cache the FieldInfo (only done once)
        _dialogFieldInfo ??= GetDialogField();

        platformView.Click += OnCustomizeDialog;
    }

    // TODO: To avoid using reflection code, the _dialog variable should be exposed as protected in the PickerHandler.Android.
    static FieldInfo? GetDialogField()
    {
        return typeof(PickerHandler).GetField("_dialog",
            BindingFlags.NonPublic |
            BindingFlags.Instance);
    }

    protected override void DisconnectHandler(MauiPicker platformView)
    {
        platformView.Click -= OnCustomizeDialog;
        base.DisconnectHandler(platformView);
    }

    void OnCustomizeDialog(object? sender, EventArgs e)
    {
        if (VirtualView is not CustomPicker customPicker)
        {
            return;
        }

        // Get dialog via reflection (unavoidable without framework changes)
        var dialog = _dialogFieldInfo?.GetValue(this) as AppCompatAlertDialog;

        // Apply background color to the dialog window
        if (dialog?.Window is not null && customPicker.DialogBackgroundColor is not null)
        {
            dialog.Window.SetBackgroundDrawable(new Android.Graphics.Drawables.ColorDrawable(customPicker.DialogBackgroundColor.ToPlatform()));
        }

        var dialogListView = dialog?.ListView;
        if (dialogListView is null)
        {
            return;
        }

        // Color the rows as the list adds them. Checked rows use SelectedTextColor, the others DialogTextColor.
        // (Wrapping ListView.Adapter isn't possible: the dialog's adapter is an AppCompat internal type that
        // .NET for Android can't create a managed object for.)
        var textColors = CreateTextColors(customPicker.DialogTextColor, customPicker.SelectedTextColor);
        if (textColors is not null)
        {
            dialogListView.SetOnHierarchyChangeListener(new RowColorListener(textColors));
        }
    }

    static ColorStateList? CreateTextColors(Color? textColor, Color? selectedTextColor)
    {
        if (textColor is null && selectedTextColor is null)
        {
            return null;
        }

        var normal = (textColor ?? selectedTextColor)!.ToPlatform();
        var selected = (selectedTextColor ?? textColor)!.ToPlatform();
        return new ColorStateList(
            [[Android.Resource.Attribute.StateChecked], []],
            [selected.ToArgb(), normal.ToArgb()]);
    }
}

/// <summary>
/// Applies the picker's text colors to each row (a CheckedTextView) when the dialog's ListView adds it.
/// </summary>
internal class RowColorListener(ColorStateList textColors) : Java.Lang.Object, AndroidViewGroup.IOnHierarchyChangeListener
{
    public void OnChildViewAdded(AndroidView? parent, AndroidView? child)
    {
        if (child is TextView row)
        {
            row.SetTextColor(textColors);
        }
    }

    public void OnChildViewRemoved(AndroidView? parent, AndroidView? child)
    {
    }
}
