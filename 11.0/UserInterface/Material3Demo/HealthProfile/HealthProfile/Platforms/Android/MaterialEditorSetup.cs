using Android.Views;
using Android.Views.InputMethods;
using HealthProfile.Controls;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

namespace HealthProfile;

static class MaterialEditorSetup
{
    // <docregion_platformviewfactory>
    public static void RegisterCustomEditor()
    {
        // With UseMaterial3 enabled, Editor uses EditorHandler2, whose platform view is MauiMaterialEditText.
        EditorHandler2.PlatformViewFactory = handler =>
        {
            // Returning null makes the handler create its default platform view, so every
            // other Editor is unchanged.
            if (handler.VirtualView is not AllergiesEditor)
                return null!;

            // Match the setup in EditorHandler2.CreatePlatformView, so the Editor keeps its Material 3 look.
            var context = MauiMaterialContextThemeWrapper.Create(handler.Context!);
            var editText = new UppercaseMaterialEditText(context)
            {
                ImeOptions = ImeAction.Done,
                Gravity = GravityFlags.Top,
                TextAlignment = global::Android.Views.TextAlignment.ViewStart,
            };
            editText.SetSingleLine(false);
            editText.SetHorizontallyScrolling(false);
            return editText;
        };
    }
    // </docregion_platformviewfactory>
}
