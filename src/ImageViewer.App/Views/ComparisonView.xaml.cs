using System.ComponentModel;
using ImageViewer.App.Services.Motion;
using ImageViewer.Core.Models;
using ImageViewer.Core.Services;
using ImageViewer.Core.ViewModels;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Storage.Streams;

namespace ImageViewer.App.Views;

public sealed partial class ComparisonView : UserControl
{
    private MainViewModel? _viewModel;
    private IViewerMotionService? _motionService;
    private int _loadVersion;
    private bool _isUpdatingSlider;
    private bool _isPanning;
    private int _panningImageIndex = -1;
    private Windows.Foundation.Point _lastPointerPosition;
    private bool _isComparisonVisible;
<<<<<<< HEAD
=======
    private bool _isOverlayVisible;
    private bool _refreshQueued;
>>>>>>> c5bd920e5a67b244568aab85d8e7e03b97bebf26

    public ComparisonView()
    {
        InitializeComponent();
        PointerWheelChanged += (_, e) =>
        {
            if (_viewModel?.ComparisonState.IsActive != true) return;
            if (e.GetCurrentPoint(this).Properties.MouseWheelDelta > 0) _viewModel.ZoomIn();
            else _viewModel.ZoomOut();
            e.Handled = true;
        };
        SizeChanged += (_, _) => UpdateRenderedTransforms();
    }

    public void Attach(MainViewModel viewModel)
    {
        _viewModel = viewModel;
        viewModel.ComparisonState.PropertyChanged += OnComparisonStateChanged;
        Refresh();
    }

    public void AttachMotionService(IViewerMotionService motionService)
    {
        _motionService = motionService;
    }

    private void OnComparisonStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ComparisonState.OverlayOpacity))
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                UpdateComparisonHud();
                UpdateOverlayControls();
                ApplyOverlayOpacity();
            });
            return;
        }

        if (e.PropertyName == nameof(ComparisonState.ImageViewports))
        {
            DispatcherQueue.TryEnqueue(UpdateRenderedTransforms);
            return;
        }

        if (_refreshQueued) return;
        _refreshQueued = true;
        DispatcherQueue.TryEnqueue(() => { _refreshQueued = false; Refresh(); });
    }

    private void Refresh()
    {
        if (_viewModel is null)
        {
            return;
        }

        UpdateComparisonHud();
        UpdateOverlayControls();

        if (!_viewModel.ComparisonState.IsActive)
        {
            HideComparison();
            return;
        }

        ShowComparison();
        _ = LoadImagesAsync(++_loadVersion);
    }

    private void ShowComparison()
    {
        if (_isComparisonVisible)
        {
            return;
        }

        _isComparisonVisible = true;
        ComparisonRoot.Visibility = Visibility.Visible;
        ViewerMotionStoryboard.AnimateOverlay(
            ComparisonRoot,
            ComparisonLayoutTransform,
            GetMotionPlan(ViewerMotionCategory.LayoutModeChange),
            isEntering: true);
    }

    private void HideComparison()
    {
        if (!_isComparisonVisible && ComparisonRoot.Visibility == Visibility.Collapsed)
        {
            ImageHost.Children.Clear();
            return;
        }

        _isComparisonVisible = false;
<<<<<<< HEAD
=======
        _loadVersion++;
>>>>>>> c5bd920e5a67b244568aab85d8e7e03b97bebf26
        ViewerMotionStoryboard.AnimateOverlay(
            ComparisonRoot,
            ComparisonLayoutTransform,
            GetMotionPlan(ViewerMotionCategory.LayoutModeChange),
            isEntering: false,
            completed: () =>
            {
                ComparisonRoot.Visibility = Visibility.Collapsed;
                ImageHost.Children.Clear();
            });
    }

    private async Task LoadImagesAsync(int loadVersion)
    {
        if (_viewModel is null)
        {
            return;
        }

        var state = _viewModel.ComparisonState;
        var items = state.DisplayedItems.ToArray();
        var loadedImages = await Task.WhenAll(items.Select((item, index) => LoadComparisonBitmapAsync(index, item.FilePath)))
            .ConfigureAwait(true);
        if (loadVersion != _loadVersion)
        {
            return;
        }

        var images = new List<FrameworkElement>(items.Length);

        foreach (var loadedImage in loadedImages.OrderBy(image => image.VisibleIndex))
        {
            var bitmap = loadedImage.Bitmap;
            if (bitmap is not null && bitmap.PixelWidth > 0 && bitmap.PixelHeight > 0)
            {
                _viewModel.SetComparisonImageDimensions(
                    loadedImage.VisibleIndex,
                    new ImageDimensions(bitmap.PixelWidth, bitmap.PixelHeight));
            }

            var image = new Image
            {
                Source = bitmap,
                Stretch = Stretch.Uniform,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch,
                RenderTransformOrigin = new Windows.Foundation.Point(0.5, 0.5)
            };

            image.RenderTransform = CreateImageTransform(loadedImage.VisibleIndex);
            image.SizeChanged += (_, _) => UpdateRenderedTransforms();
            images.Add(CreateSelectableImageFrame(
                image,
                loadedImage.VisibleIndex,
                state.ActiveImageIndex,
                bitmap is not null));
        }

        if (loadVersion != _loadVersion)
        {
            return;
        }

        RenderImages(state.Layout, images);
    }

    private static async Task<LoadedComparisonImage> LoadComparisonBitmapAsync(int visibleIndex, string filePath)
    {
        return new LoadedComparisonImage(visibleIndex, await TryLoadBitmapAsync(filePath).ConfigureAwait(true));
    }

    private void RenderImages(ComparisonLayout layout, IReadOnlyList<FrameworkElement> images)
    {
        ImageHost.Children.Clear();
        ImageHost.ColumnDefinitions.Clear();
        ImageHost.RowDefinitions.Clear();

        if (layout == ComparisonLayout.Overlay)
        {
            RenderOverlay(images);
            return;
        }

        RenderSideBySide(images);
    }

    private void RenderSideBySide(IReadOnlyList<FrameworkElement> images)
    {
        var columns = images.Count == 4 ? 2 : images.Count;
        var rows = images.Count == 4 ? 2 : 1;

        for (var row = 0; row < rows; row++)
        {
            ImageHost.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        }

        for (var column = 0; column < columns; column++)
        {
            ImageHost.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        }

        for (var index = 0; index < images.Count; index++)
        {
            Grid.SetRow(images[index], index / columns);
            Grid.SetColumn(images[index], index % columns);
            ImageHost.Children.Add(images[index]);
        }
    }

    private void RenderOverlay(IReadOnlyList<FrameworkElement> images)
    {
        for (var index = 0; index < images.Count; index++)
        {
            images[index].HorizontalAlignment = HorizontalAlignment.Stretch;
            images[index].VerticalAlignment = VerticalAlignment.Stretch;
            images[index].Opacity = index == 0 ? 1 : GetOverlayTopOpacity();
            ImageHost.Children.Add(images[index]);
        }
    }

    private Border CreateSelectableImageFrame(Image image, int visibleIndex, int activeImageIndex, bool isLoaded)
    {
        var isActive = visibleIndex == activeImageIndex;
        var frameHost = new Grid();
        frameHost.Children.Add(image);

        if (!isLoaded)
        {
            frameHost.Children.Add(new TextBlock
            {
                Text = "Image unavailable",
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Style = GetStyleResource("ViewerTextStatusStyle")
            });
        }

        frameHost.Children.Add(CreateImageStateBadge(visibleIndex, isActive));

        var border = new Border
        {
            Tag = visibleIndex,
            Padding = GetThicknessResource("ViewerComparisonImageFramePadding"),
            Style = GetStyleResource(isActive
                ? "ViewerComparisonImageActiveFrameBorderStyle"
                : "ViewerComparisonImageFrameBorderStyle"),
            Child = frameHost
        };
        border.PointerEntered += (_, _) => ProtectedCursor = InputSystemCursor.Create(InputSystemCursorShape.Hand);
        border.PointerExited += (_, _) => ProtectedCursor = null;
        AutomationProperties.SetName(
            border,
            isActive
                ? $"Active comparison image {visibleIndex + 1}"
                : $"Comparison image {visibleIndex + 1}");

        border.Tapped += (_, _) => _viewModel?.SetActiveComparisonImage(visibleIndex);
        border.PointerPressed += OnImagePointerPressed;
        border.PointerMoved += OnImagePointerMoved;
        border.PointerReleased += OnImagePointerReleased;
        border.PointerCanceled += OnImagePointerReleased;
        border.PointerCaptureLost += (_, _) => { _isPanning = false; _panningImageIndex = -1; };
        return border;
    }

    private CompositeTransform CreateImageTransform(int visibleIndex)
    {
        var viewport = GetViewport(visibleIndex);
        return new CompositeTransform
        {
            ScaleX = viewport.ZoomLevel / 100d,
            ScaleY = viewport.ZoomLevel / 100d,
            TranslateX = viewport.PanOffset.X,
            TranslateY = viewport.PanOffset.Y
        };
    }

    private ComparisonImageViewport GetViewport(int visibleIndex)
    {
        if (_viewModel is null ||
            visibleIndex < 0 ||
            visibleIndex >= _viewModel.ComparisonState.ImageViewports.Count)
        {
            return ComparisonImageViewport.Default;
        }

        return _viewModel.ComparisonState.ImageViewports[visibleIndex];
    }

    private void UpdateRenderedTransforms()
    {
        foreach (var child in ImageHost.Children.OfType<Border>())
        {
            if (child.Tag is not int visibleIndex || FindComparisonImage(child) is not Image image)
            {
                continue;
            }

            if (image.Source is not BitmapImage bitmap || child.ActualWidth <= 0 || child.ActualHeight <= 0) continue;
            var viewport = GetViewport(visibleIndex);
            var geometry = ImageViewportGeometry.Calculate(
                new ImageMetadata(bitmap.PixelWidth, bitmap.PixelHeight, 0),
                image.ActualWidth, image.ActualHeight, XamlRoot?.RasterizationScale ?? 1,
                viewport.DisplayMode, viewport.ZoomLevel, 0, new PanOffset(viewport.PanOffset.X, viewport.PanOffset.Y));
            var scale = geometry.Scale / (geometry.FitZoomPercent / 100);
            _viewModel?.SetComparisonFitZoom(visibleIndex, geometry.FitZoomPercent);
            image.RenderTransform = new CompositeTransform
            {
                ScaleX = scale,
                ScaleY = scale,
                TranslateX = geometry.Pan.X,
                TranslateY = geometry.Pan.Y
            };
            child.Clip = new RectangleGeometry { Rect = new Windows.Foundation.Rect(0, 0, child.ActualWidth, child.ActualHeight) };
        }
    }

    private void UpdateOverlayControls()
    {
        if (_viewModel is null)
        {
            return;
        }

        var isOverlayActive = _viewModel.ComparisonState.IsActive &&
                              _viewModel.ComparisonState.Layout == ComparisonLayout.Overlay;
<<<<<<< HEAD
        if (isOverlayActive)
        {
=======
        if (isOverlayActive && !_isOverlayVisible)
        {
            _isOverlayVisible = true;
>>>>>>> c5bd920e5a67b244568aab85d8e7e03b97bebf26
            OverlayControls.Visibility = Visibility.Visible;
            ViewerMotionStoryboard.AnimateOverlay(
                OverlayControls,
                OverlayControlsTransform,
                GetMotionPlan(ViewerMotionCategory.Comparison),
                isEntering: true);
        }
<<<<<<< HEAD
        else if (OverlayControls.Visibility == Visibility.Visible)
        {
=======
        else if (!isOverlayActive && _isOverlayVisible)
        {
            _isOverlayVisible = false;
>>>>>>> c5bd920e5a67b244568aab85d8e7e03b97bebf26
            ViewerMotionStoryboard.AnimateOverlay(
                OverlayControls,
                OverlayControlsTransform,
                GetMotionPlan(ViewerMotionCategory.Comparison),
                isEntering: false,
                completed: () => OverlayControls.Visibility = Visibility.Collapsed);
        }

        _isUpdatingSlider = true;
        OverlayOpacitySlider.Value = _viewModel.ComparisonState.OverlayOpacity;
        _isUpdatingSlider = false;
    }

    private void ApplyOverlayOpacity()
    {
        if (_viewModel is null || _viewModel.ComparisonState.Layout != ComparisonLayout.Overlay)
        {
            return;
        }

        for (var index = 0; index < ImageHost.Children.Count; index++)
        {
            if (ImageHost.Children[index] is FrameworkElement element)
            {
                element.Opacity = index == 0 ? 1 : GetOverlayTopOpacity();
            }
        }
    }

    private double GetOverlayTopOpacity()
    {
        return (_viewModel?.ComparisonState.OverlayOpacity ?? 50) / 100d;
    }

    private void UpdateComparisonHud()
    {
        if (_viewModel is null)
        {
            return;
        }

        var state = _viewModel.ComparisonState;
        ComparisonModeText.Text = state.Layout == ComparisonLayout.Overlay
            ? "Overlay comparison"
            : "Side-by-side comparison";
        ComparisonCountText.Text = state.ImageCount == 0
            ? "No comparison images"
            : state.Layout == ComparisonLayout.Overlay
                ? $"{state.ImageCount} images - playlist {state.FormattedDisplayedIndices} - opacity {Math.Round(state.OverlayOpacity)}%"
                : $"{state.ImageCount} images - playlist {state.FormattedDisplayedIndices}";
        ComparisonActiveText.Text = state.ActivePlaylistIndex >= 0
            ? $"Active image {state.ActiveImageIndex + 1} - playlist {state.ActivePlaylistIndex + 1}"
            : "Active image pending";
        ComparisonSyncText.Text = state.SyncZoomEnabled ? "Sync on" : "Sync off";
        OverlayOpacityText.Text = $"{Math.Round(state.OverlayOpacity)}%";
    }

    private static Border CreateImageStateBadge(int visibleIndex, bool isActive)
    {
        return new Border
        {
            Margin = GetThicknessResource("ViewerComparisonStateBadgeMargin"),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Style = GetStyleResource("ViewerComparisonStateBadgeBorderStyle"),
            Child = new TextBlock
            {
                Text = isActive ? $"Active {ImageLabel(visibleIndex)}" : $"Image {ImageLabel(visibleIndex)}",
                Style = GetStyleResource("ViewerTextBadgeStyle")
            }
        };
    }

    private static Image? FindComparisonImage(Border frame)
    {
        return frame.Child is Grid grid
            ? grid.Children.OfType<Image>().FirstOrDefault()
            : frame.Child as Image;
    }

    private static string ImageLabel(int visibleIndex)
    {
        return ((char)('A' + visibleIndex)).ToString();
    }

    private static Thickness GetThicknessResource(string key)
    {
        return (Thickness)Application.Current.Resources[key];
    }

    private static Style GetStyleResource(string key)
    {
        return (Style)Application.Current.Resources[key];
    }

    private void OnOverlayOpacitySliderChanged(object sender, Microsoft.UI.Xaml.Controls.Primitives.RangeBaseValueChangedEventArgs e)
    {
        if (_isUpdatingSlider)
        {
            return;
        }

        _viewModel?.SetOverlayOpacity(e.NewValue);
    }

    private void OnImagePointerPressed(object sender, PointerRoutedEventArgs e)
    {
        if (sender is not Border { Tag: int visibleIndex })
        {
            return;
        }

        var viewport = GetViewport(visibleIndex);
        if (viewport.DisplayMode == DisplayMode.FitToWindow || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        _isPanning = true;
        _panningImageIndex = visibleIndex;
        _lastPointerPosition = e.GetCurrentPoint(this).Position;
        ((Border)sender).CapturePointer(e.Pointer);
        e.Handled = true;
    }

    private void OnImagePointerMoved(object sender, PointerRoutedEventArgs e)
    {
        _viewModel?.ShowChrome();

        if (!_isPanning || _panningImageIndex < 0)
        {
            return;
        }

        var position = e.GetCurrentPoint(this).Position;
        var deltaX = position.X - _lastPointerPosition.X;
        var deltaY = position.Y - _lastPointerPosition.Y;
        var viewport = GetViewport(_panningImageIndex);
        var renderedPan = sender is Border frame && FindComparisonImage(frame)?.RenderTransform is CompositeTransform transform
            ? new ImagePoint(transform.TranslateX, transform.TranslateY)
            : viewport.PanOffset;
        _viewModel?.SetComparisonPan(
            _panningImageIndex,
            new ImagePoint(renderedPan.X + deltaX, renderedPan.Y + deltaY));
        _lastPointerPosition = position;
        e.Handled = true;
    }

    private void OnImagePointerReleased(object sender, PointerRoutedEventArgs e)
    {
        _isPanning = false;
        _panningImageIndex = -1;

        if (sender is Border border)
        {
            border.ReleasePointerCapture(e.Pointer);
        }
    }

    private static async Task<BitmapImage?> TryLoadBitmapAsync(string filePath)
    {
        try
        {
            await using var fileStream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var randomAccessStream = fileStream.AsRandomAccessStream();
            var bitmap = new BitmapImage();
            await bitmap.SetSourceAsync(randomAccessStream);
            return bitmap;
        }
        catch
        {
            return null;
        }
    }

    private ViewerMotionPlan GetMotionPlan(ViewerMotionCategory category)
    {
        return _motionService?.CreatePlan(category) ?? ViewerMotionService.CreateDefaultPlan(category, isReducedMotion: false);
    }

    private sealed record LoadedComparisonImage(int VisibleIndex, BitmapImage? Bitmap);
}
