// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace CommunityToolkit.WinUI;

/// <summary>
/// A markup extension that returns a collection of values of a specific <see langword="enum"/>
/// </summary>
[MarkupExtensionReturnType(ReturnType = typeof(Array))]
public sealed partial class EnumValuesExtension : MarkupExtension
{
    /// <summary>
    /// Gets or sets the <see cref="global::System.Type"/> of the target <see langword="enum"/>
    /// </summary>
    public Type? Type { get; set; }

    /// <inheritdoc/>
    protected override object ProvideValue()
    {
        ArgumentNullException.ThrowIfNull(Type);

        // Box each value as the enum type into an 'object[]' array. Creating an array of the enum type itself (as 'Enum.GetValues' does)
        // is not AOT safe, and such an array also can't be marshalled to the 'ItemsSource' of a control when dynamic code is not supported.
        Array values = Enum.GetValuesAsUnderlyingType(Type);
        object[] items = new object[values.Length];

        for (int i = 0; i < values.Length; i++)
        {
            items[i] = Enum.ToObject(Type, values.GetValue(i)!);
        }

        return items;
    }
}
