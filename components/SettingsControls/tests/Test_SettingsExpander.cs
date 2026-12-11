// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using CommunityToolkit.Tooling.TestGen;
using CommunityToolkit.Tests;
using CommunityToolkit.WinUI.Controls;

namespace SettingsControlsTests;

[TestClass]
public partial class SettingsExpanderTestClass : VisualUITestBase
{
    [UIThreadTestMethod]
    public void SimpleUIExamplePageTest(SettingsExpanderTestPage page)
    {
        var component = page.FindDescendant<SettingsExpander>();
        Assert.IsNotNull(component);
    }

    // See https://github.com/CommunityToolkit/Windows/issues/911
    [UIThreadTestMethod]
    public void HeaderCardDoesNotExposeInvokePatternTest(SettingsExpanderTestPage page)
    {
        var expander = page.FindDescendant<SettingsExpander>();
        Assert.IsNotNull(expander);

        // The header card of the expander is not clickable, the expander itself is what gets toggled
        var headerCard = expander.FindDescendant<SettingsCard>();
        Assert.IsNotNull(headerCard);
        Assert.IsFalse(headerCard.IsClickEnabled);

        AutomationPeer peer = FrameworkElementAutomationPeer.CreatePeerForElement(headerCard);

        Assert.IsNull(peer.GetPattern(PatternInterface.Invoke));
    }
}
