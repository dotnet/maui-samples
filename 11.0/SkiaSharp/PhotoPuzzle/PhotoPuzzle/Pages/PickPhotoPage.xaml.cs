using SkiaSharp;

namespace PhotoPuzzle;

public partial class PickPhotoPage : ContentPage
{
	public PickPhotoPage()
	{
		InitializeComponent();
	}

    async void OnPickButtonClicked(object sender, EventArgs args)
    {
        // Load bitmap from photo library
        var photos = await MediaPicker.Default.PickPhotosAsync(new MediaPickerOptions { SelectionLimit = 1 });
        FileResult photo = photos.FirstOrDefault();
        if (photo != null)
        {
            using (Stream stream = await photo.OpenReadAsync())
            {
                if (stream != null)
                {
                    SKBitmap bitmap = SKBitmap.Decode(stream);
                    await Navigation.PushAsync(new RotatePhotoPage(bitmap));
                }
            }
        }
    }

    async void OnSampleButtonClicked(object sender, EventArgs args)
    {
        // Load the sample picture that's embedded in the app
        using (Stream stream = typeof(PickPhotoPage).Assembly.GetManifestResourceStream("PhotoPuzzle.Media.sample.jpg"))
        {
            SKBitmap bitmap = SKBitmap.Decode(stream);
            await Navigation.PushAsync(new RotatePhotoPage(bitmap));
        }
    }
}
