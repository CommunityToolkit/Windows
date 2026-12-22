// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using CommunityToolkit.WinUI.Animations;

namespace BehaviorsExperiment.Samples;

[ToolkitSample(id: nameof(InvokeActionsActivitySample), "InvokeActionsActivity", description: $"A sample for showing how to create and use a {nameof(StartAnimationActivity)} behavior.")]
public sealed partial class InvokeActionsActivitySample : Page
{
    // For 'ChangeDependencyPropertyAction'. No 'x:Bind' syntax for 'TextBlock' itself compiles on all of UWP, WinUI and Uno.
    public static DependencyProperty TextForegroundProperty => TextBlock.ForegroundProperty;

    public InvokeActionsActivitySample()
    {
        this.InitializeComponent();
    }
}
