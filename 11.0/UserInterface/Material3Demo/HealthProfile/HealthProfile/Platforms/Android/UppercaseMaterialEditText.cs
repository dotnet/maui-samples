using Android.Content;
using Android.Text;
using Android.Util;
using Microsoft.Maui.Platform;

namespace HealthProfile;

// <docregion_custom_edittext>
// Subclasses the public Material 3 EditText that EditorHandler2 uses, and capitalizes
// the text as the user types.
public class UppercaseMaterialEditText : MauiMaterialEditText
{
    public UppercaseMaterialEditText(Context context) : base(context)
    {
        AddAllCapsFilter();
    }

    public UppercaseMaterialEditText(Context context, IAttributeSet? attrs) : base(context, attrs)
    {
        AddAllCapsFilter();
    }

    // An input filter changes text before the EditText stores it, so it works with the
    // keyboard's suggestions and keeps Editor.Text in sync. The handler's MaxLength
    // mapping keeps existing filters when it adds its own.
    void AddAllCapsFilter()
    {
        SetFilters([.. GetFilters() ?? [], new InputFilterAllCaps()]);
    }
}
// </docregion_custom_edittext>
