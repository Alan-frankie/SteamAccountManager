using System;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace SteamAccountManager.WinUI.Helpers;

public static class ToolbarScrollViewerPadding
{
	private sealed class Attachment
	{
		public bool LoadedAttached { get; set; }

		public long VisibilityToken { get; set; }
	}

	public static readonly DependencyProperty IsEnabledProperty = DependencyProperty.RegisterAttached("IsEnabled", typeof(bool), typeof(ToolbarScrollViewerPadding), new PropertyMetadata(false, OnIsEnabledChanged));

	public static readonly DependencyProperty ReserveProperty = DependencyProperty.RegisterAttached("Reserve", typeof(double), typeof(ToolbarScrollViewerPadding), new PropertyMetadata(12.0, OnReserveChanged));

	private static readonly ConditionalWeakTable<ScrollViewer, Attachment> Attachments = new ConditionalWeakTable<ScrollViewer, Attachment>();

	public static bool GetIsEnabled(DependencyObject element)
	{
		return (bool)element.GetValue(IsEnabledProperty);
	}

	public static void SetIsEnabled(DependencyObject element, bool value)
	{
		element.SetValue(IsEnabledProperty, value);
	}

	public static double GetReserve(DependencyObject element)
	{
		return (double)element.GetValue(ReserveProperty);
	}

	public static void SetReserve(DependencyObject element, double value)
	{
		element.SetValue(ReserveProperty, value);
	}

	private static void OnIsEnabledChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
	{
		if (dependencyObject is ScrollViewer scrollViewer)
		{
			object newValue = args.NewValue;
			if (newValue is bool && (bool)newValue)
			{
				Attach(scrollViewer);
			}
			else
			{
				Detach(scrollViewer);
			}
		}
	}

	private static void OnReserveChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
	{
		if (dependencyObject is ScrollViewer scrollViewer && GetIsEnabled(scrollViewer))
		{
			Update(scrollViewer);
		}
	}

	private static void Attach(ScrollViewer scrollViewer)
	{
		Attachment value = Attachments.GetValue(scrollViewer, (ScrollViewer _) => new Attachment());
		if (value.LoadedAttached)
		{
			Update(scrollViewer);
			return;
		}
		scrollViewer.Loaded += ScrollViewer_Loaded;
		scrollViewer.Unloaded += ScrollViewer_Unloaded;
		scrollViewer.SizeChanged += ScrollViewer_SizeChanged;
		value.LoadedAttached = true;
		if (scrollViewer.IsLoaded)
		{
			RegisterVisibilityCallback(scrollViewer, value);
			Update(scrollViewer);
		}
	}

	private static void Detach(ScrollViewer scrollViewer)
	{
		if (Attachments.TryGetValue(scrollViewer, out Attachment value))
		{
			if (value.LoadedAttached)
			{
				scrollViewer.Loaded -= ScrollViewer_Loaded;
				scrollViewer.Unloaded -= ScrollViewer_Unloaded;
				scrollViewer.SizeChanged -= ScrollViewer_SizeChanged;
				value.LoadedAttached = false;
			}
			UnregisterVisibilityCallback(scrollViewer, value);
			scrollViewer.ClearValue(Control.PaddingProperty);
			Attachments.Remove(scrollViewer);
		}
	}

	private static void ScrollViewer_Loaded(object sender, RoutedEventArgs args)
	{
		if (sender is ScrollViewer scrollViewer && Attachments.TryGetValue(scrollViewer, out Attachment value))
		{
			RegisterVisibilityCallback(scrollViewer, value);
			Update(scrollViewer);
		}
	}

	private static void ScrollViewer_Unloaded(object sender, RoutedEventArgs args)
	{
		if (sender is ScrollViewer scrollViewer && Attachments.TryGetValue(scrollViewer, out Attachment value))
		{
			UnregisterVisibilityCallback(scrollViewer, value);
		}
	}

	private static void ScrollViewer_SizeChanged(object sender, SizeChangedEventArgs args)
	{
		if (sender is ScrollViewer scrollViewer)
		{
			Update(scrollViewer);
		}
	}

	private static void RegisterVisibilityCallback(ScrollViewer scrollViewer, Attachment attachment)
	{
		if (attachment.VisibilityToken == 0L)
		{
			attachment.VisibilityToken = scrollViewer.RegisterPropertyChangedCallback(ScrollViewer.ComputedHorizontalScrollBarVisibilityProperty, delegate
			{
				Update(scrollViewer);
			});
		}
	}

	private static void UnregisterVisibilityCallback(ScrollViewer scrollViewer, Attachment attachment)
	{
		if (attachment.VisibilityToken != 0L)
		{
			scrollViewer.UnregisterPropertyChangedCallback(ScrollViewer.ComputedHorizontalScrollBarVisibilityProperty, attachment.VisibilityToken);
			attachment.VisibilityToken = 0L;
		}
	}

	private static void Update(ScrollViewer scrollViewer)
	{
		double num = ((scrollViewer.ComputedHorizontalScrollBarVisibility == Visibility.Visible) ? Math.Max(0.0, GetReserve(scrollViewer)) : 0.0);
		Thickness padding = scrollViewer.Padding;
		if (Math.Abs(padding.Bottom - num) > 0.1)
		{
			scrollViewer.Padding = new Thickness(padding.Left, padding.Top, padding.Right, num);
		}
	}
}
