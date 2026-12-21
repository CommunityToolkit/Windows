// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.Xaml.Interactivity;
using WinRT;

namespace CommunityToolkit.WinUI.Behaviors;

/// <summary>
/// A class for listening to an element enter or exit the ScrollViewer viewport
/// </summary>
public partial class ViewportBehavior : LoadedDependentBehavior<FrameworkElement>
{
    /// <summary>
    /// The ScrollViewer hosting this element.
    /// </summary>
    private ScrollViewer? _hostScrollViewer;

    /// <summary>
    /// Associated element fully enter the ScrollViewer viewport event
    /// </summary>
    public event EventHandler? EnteredViewport;

    /// <summary>
    /// Associated element fully exit the ScrollViewer viewport event
    /// </summary>
    public event EventHandler? ExitedViewport;

    /// <summary>
    /// Associated element enter the ScrollViewer viewport event
    /// </summary>
    public event EventHandler? EnteringViewport;

    /// <summary>
    /// Associated element exit the ScrollViewer viewport event
    /// </summary>
    public event EventHandler? ExitingViewport;

    /// <inheritdoc/>
    protected override void OnAssociatedObjectLoaded()
    {
        if (AssociatedObject is not { } element)
        {
            return;
        }

        _hostScrollViewer = element.FindAscendant<ScrollViewer>();
        if (_hostScrollViewer == null)
        {
            throw new InvalidOperationException("This behavior can only be attached to an element which has a ScrollViewer as a parent.");
        }

        _hostScrollViewer.ViewChanged += ParentScrollViewer_ViewChanged;
    }

    /// <inheritdoc/>
    protected override void OnAssociatedObjectUnloaded()
    {
        if (_hostScrollViewer is not null)
        {
            _hostScrollViewer.ViewChanged -= ParentScrollViewer_ViewChanged;
            _hostScrollViewer = null;
        }
    }

    [DynamicWindowsRuntimeCast(typeof(ScrollViewer))]
    private void ParentScrollViewer_ViewChanged(object? sender, ScrollViewerViewChangedEventArgs e)
    {
        var hostScrollViewer = (ScrollViewer)sender!;

        if (AssociatedObject is not { } element)
        {
            return;
        }

        var associatedElementRect = element
            .TransformToVisual(hostScrollViewer)
            .TransformBounds(new Rect(0, 0, element.ActualWidth, element.ActualHeight));

        var hostScrollViewerRect = new Rect(0, 0, hostScrollViewer.ActualWidth, hostScrollViewer.ActualHeight);

        if (hostScrollViewerRect.Contains(new Point(associatedElementRect.Left, associatedElementRect.Top)) ||
            hostScrollViewerRect.Contains(new Point(associatedElementRect.Right, associatedElementRect.Top)) ||
            hostScrollViewerRect.Contains(new Point(associatedElementRect.Right, associatedElementRect.Bottom)) ||
            hostScrollViewerRect.Contains(new Point(associatedElementRect.Left, associatedElementRect.Bottom)))
        {
            IsInViewport = true;

            if (hostScrollViewerRect.Contains(new Point(associatedElementRect.Left, associatedElementRect.Top)) &&
                hostScrollViewerRect.Contains(new Point(associatedElementRect.Right, associatedElementRect.Top)) &&
                hostScrollViewerRect.Contains(new Point(associatedElementRect.Right, associatedElementRect.Bottom)) &&
                hostScrollViewerRect.Contains(new Point(associatedElementRect.Left, associatedElementRect.Bottom)))
            {
                IsFullyInViewport = true;
            }
            else
            {
                IsFullyInViewport = false;
            }
        }
        else
        {
            IsInViewport = false;
        }
    }
}
