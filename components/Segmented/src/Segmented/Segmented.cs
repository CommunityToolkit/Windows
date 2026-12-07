// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using CommunityToolkit.WinUI.Automation.Peers;
using Windows.System;

namespace CommunityToolkit.WinUI.Controls;

/// <summary>
/// A control that displays a set of items that can be selected by the user.
/// </summary>
public partial class Segmented : ListViewBase
{
    private int _internalSelectedIndex = -1;
    private bool _hasLoaded = false;

    /// <summary>
    /// Creates a new instance of <see cref="Segmented"/>.
    /// </summary>
    public Segmented()
    {
        this.DefaultStyleKey = typeof(Segmented);

        RegisterPropertyChangedCallback(SelectedIndexProperty, OnSelectedIndexChanged);
    }

    /// <inheritdoc/>
    protected override AutomationPeer OnCreateAutomationPeer() => new SegmentedAutomationPeer(this);

    /// <inheritdoc/>
    protected override DependencyObject GetContainerForItemOverride() => new SegmentedItem();

    /// <inheritdoc/>
    protected override bool IsItemItsOwnContainerOverride(object item)
        => item is SegmentedItem;

    /// <inheritdoc/>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (!_hasLoaded)
        {
            SelectedIndex = -1;
            SelectedIndex = _internalSelectedIndex;
            _hasLoaded = true;
        }

        PreviewKeyDown -= Segmented_PreviewKeyDown;
        PreviewKeyDown += Segmented_PreviewKeyDown;
    }

    /// <inheritdoc/>
    protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
    {
        base.PrepareContainerForItemOverride(element, item);

        if (element is SegmentedItem segmentedItem)
        {
            segmentedItem.UpdateOrientation(Orientation);
        }
    }

    private void Segmented_PreviewKeyDown(object sender, KeyRoutedEventArgs e)
    {
        var dir = e.Key switch
        {
#if !HAS_UNO
            // Invert left/right when the flow direction is right to left
            VirtualKey.Left when FlowDirection is FlowDirection.RightToLeft => 1,
            VirtualKey.Right when FlowDirection is FlowDirection.RightToLeft => -1,
#endif

            // Decrement if left/up or increment if right/up
            VirtualKey.Left or VirtualKey.Up => -1,
            VirtualKey.Right or VirtualKey.Down => 1,

            // Otherwise don't adjust
            _ => 0,
        };

        if (dir is not 0)
        {
            e.Handled = MoveFocus(dir);
        }
    }

    /// <summary>
    /// Adjust the selected item and range based on keyboard input.
    /// This is used to override the ListView behaviors for up/down arrow manipulation vs left/right for a horizontal control
    /// </summary>
    /// <param name="adjustment">The signed number of indicies to shift the focus.</param>
    /// <returns>True if the focus was moved, false otherwise</returns>
    private bool MoveFocus(int adjustment)
    {
        var currentContainerItem = GetCurrentContainerItem();
        if (currentContainerItem is null)
            return false;

        var currentItem = ItemFromContainer(currentContainerItem);
        var previousIndex = Items.IndexOf(currentItem);

        // Apply the adjustment, with a clamp
        var index = Math.Clamp(previousIndex + adjustment, 0, Items.Count);

        // Only do stuff if the index is actually changing
        if (index == previousIndex || ContainerFromIndex(index) is not SegmentedItem newItem)
            return false;

        newItem.Focus(FocusState.Keyboard);
        return true;
    }

    private SegmentedItem? GetCurrentContainerItem()
    {
        if (ControlHelpers.IsXamlRootAvailable && XamlRoot != null)
        {
            return FocusManager.GetFocusedElement(XamlRoot) as SegmentedItem;
        }
        else
        {
            // Obsolete on WinUI 3/Uno, but required as a fallback where XamlRoot is unavailable (e.g. UWP).
#pragma warning disable CS0618
            return FocusManager.GetFocusedElement() as SegmentedItem;
#pragma warning restore CS0618
        }
    }

    private void OnSelectedIndexChanged(DependencyObject sender, DependencyProperty dp)
    {
        // This is a workaround for https://github.com/microsoft/microsoft-ui-xaml/issues/8257
        if (_internalSelectedIndex == -1 && SelectedIndex > -1)
        {
            // We catch the correct SelectedIndex and save it.
            _internalSelectedIndex = SelectedIndex;
        }
    }

    private void OnOrientationChanged()
    {
        for (int i = 0; i < Items.Count; i++)
        {
            if (ContainerFromIndex(i) is SegmentedItem item)
            {
                item.UpdateOrientation(Orientation);
            }
        }
    }
}
