// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Runtime.InteropServices;
#if WINUI3
using Microsoft.UI.Xaml.Automation.Provider;
#else
using Windows.UI.Xaml.Automation.Provider;
#endif

namespace CommunityToolkit.WinUI.Controls;

/// <summary>
/// AutomationPeer for SettingsCard
/// </summary>
public partial class SettingsCardAutomationPeer : ButtonBaseAutomationPeer, IInvokeProvider
{
    // UIA_E_ELEMENTNOTENABLED, which UI Automation clients surface as ElementNotEnabledException.
    private const int UiaElementNotEnabled = unchecked((int)0x80040200);

    /// <summary>
    /// Initializes a new instance of the <see cref="SettingsCard"/> class.
    /// </summary>
    /// <param name="owner">SettingsCard</param>
    public SettingsCardAutomationPeer(SettingsCard owner)
        : base(owner)
    {
    }

    /// <summary>
    /// Gets the control type for the element that is associated with the UI Automation peer.
    /// </summary>
    /// <returns>The control type.</returns>
    protected override AutomationControlType GetAutomationControlTypeCore()
    {
        if (Owner is SettingsCard settingsCard && settingsCard.IsClickEnabled)
        {
            return AutomationControlType.Button;
        }
        else
        {
            return AutomationControlType.Group;
        }
    }

    /// <summary>
    /// Called by GetClassName that gets a human readable name that, in addition to AutomationControlType,
    /// differentiates the control represented by this AutomationPeer.
    /// </summary>
    /// <returns>The string that contains the name.</returns>
    protected override string GetClassNameCore()
    {
        return Owner.GetType().Name;
    }

    /// <inheritdoc/>
    protected override string GetNameCore()
    {
        // We only want to announce the button card name if it is clickable, else it's just a regular card that does not receive focus
        if (Owner is SettingsCard owner && owner.IsClickEnabled)
        {
            string name = AutomationProperties.GetName(owner);
            if (!string.IsNullOrEmpty(name))
            {
                return name;
            }
            else
            {
                if (owner.Header is string headerString && !string.IsNullOrEmpty(headerString))
                {
                    return headerString;
                }
            }
        }

        return base.GetNameCore();
    }

    /// <inheritdoc/>
    protected override object? GetPatternCore(PatternInterface patternInterface)
    {
        if (patternInterface == PatternInterface.Invoke)
        {
            if (Owner is SettingsCard settingsCard && settingsCard.IsClickEnabled)
            {
                // Only provide Invoke pattern if the card is clickable
                return this;
            }
            else
            {
                // Not clickable, do not provide Invoke pattern
                return null;
            }
        }

        return base.GetPatternCore(patternInterface);
    }

    /// <summary>
    /// Sends a request to activate the clickable <see cref="SettingsCard"/> associated with the automation peer.
    /// Raises the <see cref="AutomationEvents.InvokePatternOnInvoked"/> event and executes the card's <see cref="ButtonBase.Command"/>.
    /// </summary>
    /// <remarks>
    /// The <see cref="ButtonBase.Click"/> event is not raised: the platform does not expose a way for a <see cref="ButtonBase"/> subclass to raise it.
    /// </remarks>
    /// <exception cref="COMException">The card is not enabled (UIA_E_ELEMENTNOTENABLED).</exception>
    public void Invoke()
    {
        if (!IsEnabled())
        {
            throw new COMException("The SettingsCard is not enabled.", UiaElementNotEnabled);
        }

        // Invoke is only advertised for a clickable card, but a client can hold on to the provider after IsClickEnabled changes.
        if (Owner is not SettingsCard { IsClickEnabled: true } settingsCard)
        {
            return;
        }

        if (ListenerExists(AutomationEvents.InvokePatternOnInvoked))
        {
            RaiseAutomationEvent(AutomationEvents.InvokePatternOnInvoked);
        }

        if (settingsCard.Command is { } command && command.CanExecute(settingsCard.CommandParameter))
        {
            command.Execute(settingsCard.CommandParameter);
        }
    }
}
