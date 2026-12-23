// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using CommunityToolkit.Tooling.TestGen;
using CommunityToolkit.Tests;
using CommunityToolkit.WinUI.Controls;
using System.Windows.Input;
using Windows.UI;
using WinRT;

#if WINAPPSDK
using Microsoft.UI.Xaml.Automation.Provider;
#else
using Windows.UI.Xaml.Automation.Provider;
#endif

namespace SettingsControlsTests;

[TestClass]
public partial class SettingsCardTestClass : VisualUITestBase
{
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

    // See https://github.com/CommunityToolkit/Windows/issues/911
    [UIThreadTestMethod]
    public void ClickableCardExposesInvokePatternTest(SettingsCard card)
    {
        card.IsClickEnabled = true;

        AutomationPeer peer = FrameworkElementAutomationPeer.CreatePeerForElement(card);

        Assert.IsInstanceOfType(peer, typeof(SettingsCardAutomationPeer));
        Assert.AreEqual(AutomationControlType.Button, peer.GetAutomationControlType());
        Assert.IsNotNull(peer.GetPattern(PatternInterface.Invoke) as IInvokeProvider);
    }

    [UIThreadTestMethod]
    public void NonClickableCardDoesNotExposeInvokePatternTest(SettingsCard card)
    {
        AutomationPeer peer = FrameworkElementAutomationPeer.CreatePeerForElement(card);

        Assert.AreEqual(AutomationControlType.Group, peer.GetAutomationControlType());
        Assert.IsNull(peer.GetPattern(PatternInterface.Invoke));

        // The pattern follows IsClickEnabled for an existing peer
        card.IsClickEnabled = true;

        Assert.AreEqual(AutomationControlType.Button, peer.GetAutomationControlType());
        Assert.IsNotNull(peer.GetPattern(PatternInterface.Invoke) as IInvokeProvider);

        card.IsClickEnabled = false;

        Assert.AreEqual(AutomationControlType.Group, peer.GetAutomationControlType());
        Assert.IsNull(peer.GetPattern(PatternInterface.Invoke));
    }

    [UIThreadTestMethod]
    public void InvokeRaisesClickAndExecutesCommandTest(SettingsCard card)
    {
        TestCommand command = new();
        int clickCount = 0;

        card.IsClickEnabled = true;
        card.Command = command;
        card.CommandParameter = "parameter";
        card.Click += (_, _) => clickCount++;

        GetInvokeProvider(card).Invoke();

        Assert.AreEqual(1, clickCount);
        Assert.AreEqual(1, command.ExecuteCount);
        Assert.AreEqual("parameter", command.LastParameter);
    }

    [UIThreadTestMethod]
    public void InvokeRespectsCommandCanExecuteTest(SettingsCard card)
    {
        TestCommand command = new() { CanExecuteResult = false };
        int clickCount = 0;

        card.IsClickEnabled = true;
        card.Command = command;
        card.Click += (_, _) => clickCount++;

        // A command that can't be executed disables the card, same as for a Button
        Assert.IsFalse(card.IsEnabled);

        AssertInvokeThrowsElementNotEnabled(GetInvokeProvider(card));

        Assert.AreEqual(0, clickCount);
        Assert.AreEqual(0, command.ExecuteCount);
    }

    [UIThreadTestMethod]
    public void InvokeOnDisabledCardThrowsTest(SettingsCard card)
    {
        TestCommand command = new();
        int clickCount = 0;

        card.IsClickEnabled = true;
        card.Command = command;
        card.Click += (_, _) => clickCount++;

        IInvokeProvider provider = GetInvokeProvider(card);

        card.IsEnabled = false;

        AssertInvokeThrowsElementNotEnabled(provider);

        Assert.AreEqual(0, clickCount);
        Assert.AreEqual(0, command.ExecuteCount);
    }

    private static void AssertInvokeThrowsElementNotEnabled(IInvokeProvider provider)
    {
        try
        {
            provider.Invoke();

            Assert.Fail("Invoke should have thrown for a disabled card.");
        }
        catch (Exception e)
        {
            // UIA_E_ELEMENTNOTENABLED, which is ElementNotEnabledException in the managed projections
            Assert.AreEqual(unchecked((int)0x80040200), e.HResult);
        }
    }

    private static IInvokeProvider GetInvokeProvider(SettingsCard card)
    {
        AutomationPeer peer = FrameworkElementAutomationPeer.CreatePeerForElement(card);

        Assert.IsTrue(peer.GetPattern(PatternInterface.Invoke) is IInvokeProvider);

        return (IInvokeProvider)peer.GetPattern(PatternInterface.Invoke);
    }

    private sealed partial class TestCommand : ICommand
    {
        public bool CanExecuteResult { get; set; } = true;

        public int ExecuteCount { get; private set; }

        public object? LastParameter { get; private set; }

#pragma warning disable CS0067 // The event is never used
        public event EventHandler? CanExecuteChanged;
#pragma warning restore CS0067

        public bool CanExecute(object? parameter) => CanExecuteResult;

        public void Execute(object? parameter)
        {
            ExecuteCount++;
            LastParameter = parameter;
        }
    }

    [UIThreadTestMethod]
    public async Task IsEnabledChangedWhileUnloadedTest()
    {
        var card = new SettingsCard { Header = "Header", HeaderIcon = new BitmapIcon() };

        await LoadTestContentAsync(card);
        var enabledLook = GetLook(card);

        card.IsEnabled = false;
        await CompositionTargetHelper.ExecuteAfterCompositionRenderingAsync(() => { });
        var disabledLook = GetLook(card);

        Assert.AreNotEqual(enabledLook.HeaderColor, disabledLook.HeaderColor);
        Assert.AreNotEqual(enabledLook.IconOpacity, disabledLook.IconOpacity);

        await UnloadTestContentAsync(card);
        card.IsEnabled = true;
        await LoadTestContentAsync(card);

        Assert.AreEqual(enabledLook, GetLook(card), "Card enabled while unloaded doesn't look enabled.");

        await UnloadTestContentAsync(card);
        card.IsEnabled = false;
        await LoadTestContentAsync(card);

        Assert.AreEqual(disabledLook, GetLook(card), "Card disabled while unloaded doesn't look disabled.");
    }

    [DynamicWindowsRuntimeCast(typeof(ContentPresenter))]
    [DynamicWindowsRuntimeCast(typeof(SolidColorBrush))]
    private static (Color HeaderColor, double IconOpacity) GetLook(SettingsCard card)
    {
        var header = (ContentPresenter)card.FindDescendant(SettingsCard.HeaderPresenter)!;
        var icon = card.FindDescendant(SettingsCard.HeaderIconPresenterHolder)!;

        return (((SolidColorBrush)header.Foreground).Color, icon.Opacity);
    }
}
