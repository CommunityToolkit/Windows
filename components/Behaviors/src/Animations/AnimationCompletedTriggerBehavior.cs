// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using CommunityToolkit.WinUI.Animations;
using Microsoft.Xaml.Interactivity;

namespace CommunityToolkit.WinUI.Behaviors;

/// <summary>
/// A custom <see cref="Trigger"/> that fires whenever a linked <see cref="AnimationSet"/> completes.
/// </summary>
public sealed class AnimationCompletedTriggerBehavior : EventTrigger<AnimationSet>
{
    /// <inheritdoc/>
    protected override void RegisterEvent(AnimationSet source)
    {
        source.Completed += OnEvent;
    }

    /// <inheritdoc/>
    protected override void UnregisterEvent(AnimationSet source)
    {
        source.Completed -= OnEvent;
    }
}
