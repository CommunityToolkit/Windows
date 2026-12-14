// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Runtime.InteropServices;
using System.Windows.Input;
using CommunityToolkit.Tooling.TestGen;
using CommunityToolkit.Tests;
using CommunityToolkit.WinUI.Controls;
#if WINUI3
using Microsoft.UI.Xaml.Automation.Provider;
#else
using Windows.UI.Xaml.Automation.Provider;
#endif

namespace SettingsControlsTests;

[TestClass]
public partial class SettingsCardTestClass : VisualUITestBase
{
    // UIA_E_ELEMENTNOTENABLED
    private const int UiaElementNotEnabled = unchecked((int)0x80040200);

    [UIThreadTestMethod]
    public void EmptyNameTest(SettingsCard card)
    {
        // See https://github.com/CommunityToolkit/Windows/issues/310#issue-2066181868
        card.Name = string.Empty;
    }

    [UIThreadTestMethod]
    public void EmptyDescriptionTest(SettingsCard card)
    {
        // See https://github.com/CommunityToolkit/Windows/issues/310#issue-2066181868
        card.Description = string.Empty;
    }

    [UIThreadTestMethod]
    public void SimpleUIExamplePageTest(SettingsCardTestPage page)
    {
        var component = page.FindDescendant<SettingsCard>();
        Assert.IsNotNull(component);
    }

    // See https://github.com/CommunityToolkit/Windows/issues/391
    [UIThreadTestMethod]
    public void ClickableCard_ProvidesInvokePattern(SettingsCard card)
    {
        card.IsClickEnabled = true;

        var peer = FrameworkElementAutomationPeer.CreatePeerForElement(card);

        Assert.IsInstanceOfType(peer.GetPattern(PatternInterface.Invoke), typeof(IInvokeProvider));
    }

    [UIThreadTestMethod]
    public void ClickableCard_Invoke_ExecutesCommandOnce(SettingsCard card)
    {
        var command = new TestCommand();
        card.IsClickEnabled = true;
        card.Command = command;
        card.CommandParameter = "parameter";

        var provider = (IInvokeProvider)FrameworkElementAutomationPeer.CreatePeerForElement(card).GetPattern(PatternInterface.Invoke);
        provider.Invoke();

        Assert.AreEqual(1, command.ExecuteCount);
        Assert.AreEqual("parameter", command.LastParameter);
    }

    [UIThreadTestMethod]
    public void ClickableCard_Invoke_SkipsCommandThatCannotExecute(SettingsCard card)
    {
        var command = new TestCommand();
        card.IsClickEnabled = true;
        card.Command = command;

        // Set after assigning Command: ButtonBase disables itself if CanExecute is already false.
        command.CanExecuteResult = false;

        var provider = (IInvokeProvider)FrameworkElementAutomationPeer.CreatePeerForElement(card).GetPattern(PatternInterface.Invoke);
        provider.Invoke();

        Assert.AreEqual(0, command.ExecuteCount);
    }

    [UIThreadTestMethod]
    public void DisabledCard_Invoke_ThrowsElementNotEnabled(SettingsCard card)
    {
        var command = new TestCommand();
        card.IsClickEnabled = true;
        card.Command = command;
        card.IsEnabled = false;

        var provider = (IInvokeProvider)FrameworkElementAutomationPeer.CreatePeerForElement(card);

        try
        {
            provider.Invoke();
            Assert.Fail("Invoke on a disabled SettingsCard should throw.");
        }
        catch (COMException ex)
        {
            Assert.AreEqual(UiaElementNotEnabled, ex.HResult);
        }

        Assert.AreEqual(0, command.ExecuteCount);
    }

    [UIThreadTestMethod]
    public void NonClickableCard_DoesNotProvideInvokePattern(SettingsCard card)
    {
        var command = new TestCommand();
        card.IsClickEnabled = false;
        card.Command = command;

        var peer = FrameworkElementAutomationPeer.CreatePeerForElement(card);

        Assert.IsNull(peer.GetPattern(PatternInterface.Invoke));

        // A client holding on to the provider must not be able to activate a card that isn't clickable.
        ((IInvokeProvider)peer).Invoke();
        Assert.AreEqual(0, command.ExecuteCount);
    }

    private sealed partial class TestCommand : ICommand
    {
        public bool CanExecuteResult { get; set; } = true;

        public int ExecuteCount { get; private set; }

        public object? LastParameter { get; private set; }

        public event EventHandler? CanExecuteChanged { add { } remove { } }

        public bool CanExecute(object? parameter) => CanExecuteResult;

        public void Execute(object? parameter)
        {
            ExecuteCount++;
            LastParameter = parameter;
        }
    }
}
