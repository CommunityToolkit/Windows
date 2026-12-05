// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace TokenizingTextBoxExperiment.Samples;

/// <summary>
/// Sample of strongly-typed data for <see cref="CommunityToolkit.WinUI.Controls.TokenizingTextBox"/>.
/// </summary>
#if WINDOWS_UWP || WINDOWS_WINAPPSDK
// Bound with '{Binding}' and 'TextMemberPath' (which can't use x:Bind), so it needs
// a trimming and AOT safe 'ICustomPropertyProvider' implementation.
[WinRT.GeneratedBindableCustomProperty]
#endif
public partial class SampleDataType
{
    /// <summary>
    /// Gets or sets symbol to display.
    /// </summary>
    public Symbol Icon { get; set; }

    /// <summary>
    /// Gets or sets text to display.
    /// </summary>
    public string? Text { get; set; }

    public override string ToString()
    {
        return Text!;
    }
}
