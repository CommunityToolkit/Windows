// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using CommunityToolkit.Tests;
using CommunityToolkit.Tooling.TestGen;
using CommunityToolkit.WinUI.Behaviors;
using Microsoft.Xaml.Interactivity;

namespace BehaviorsTests;

[TestClass]
public partial class LoadedDependentBehaviorsTestClass : VisualUITestBase
{
    [UIThreadTestMethod]
    public async Task AutoSelectBehaviorAttachedToLoadedTextBoxTest()
    {
        var textBox = new TextBox { Text = "Test Text" };

        // Keep a Loaded handler on the element: on WinUI, subscribing to Loaded on a loaded element after all of its
        // Loaded handlers were removed (as LoadTestContentAsync does) resets IsLoaded and the event isn't raised again
        textBox.Loaded += static (_, _) => { };

        await LoadTestContentAsync(textBox);

        Assert.IsTrue(textBox.IsLoaded, "TextBox didn't load.");

        Interaction.GetBehaviors(textBox).Add(new AutoSelectBehavior());

        Assert.AreEqual("Test Text", textBox.SelectedText, "Text wasn't selected when attaching to a loaded TextBox.");
    }

    [UIThreadTestMethod]
    public async Task ViewportBehaviorDetachedBeforeLoadTest()
    {
        var border = new Border { Width = 10, Height = 10 };
        var scrollViewer = new ScrollViewer { Content = border };
        var behavior = new ViewportBehavior();

        var behaviors = Interaction.GetBehaviors(border);
        behaviors.Add(behavior);
        behaviors.Remove(behavior);

        Assert.IsNull(behavior.AssociatedObject, "Behavior didn't detach.");

        // Nothing must be left subscribed to the element by the detached behavior
        await LoadTestContentAsync(scrollViewer);

        Assert.IsTrue(border.IsLoaded, "Element didn't load.");
        Assert.IsNull(behavior.AssociatedObject, "Behavior was attached again.");
    }
}
