// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.Xaml.Interactivity;

namespace CommunityToolkit.WinUI.Behaviors;

/// <summary>
/// This behavior automatically selects the entire content of the associated <see cref="TextBox"/> when it is loaded.
/// </summary>
public sealed class AutoSelectBehavior : LoadedDependentBehavior<TextBox>
{
    /// <inheritdoc/>
    protected override void OnAssociatedObjectLoaded(TextBox associatedObject)
    {
        associatedObject.SelectAll();
    }

    /// <inheritdoc/>
    protected override void OnAssociatedObjectUnloaded(TextBox associatedObject)
    {
    }
}

