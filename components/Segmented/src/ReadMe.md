
# Windows Community Toolkit - Segmented

This package is part of the [Windows Community Toolkit](https://aka.ms/toolkit/windows) from the [.NET Foundation](https://dotnetfoundation.org).

## Package Contents

This package contains the following controls in the `CommunityToolkit.WinUI.Controls` namespace:

- Segmented

On Windows, `Segmented` exposes the UI Automation Selection pattern and its items
expose the SelectionItem pattern through native list automation peers. Set
`AutomationProperties.Name` on the control to provide an accessible name.

## Which Package is for me?

If you're developing with _UWP/WinUI 2_ you should be using the `CommunityToolkit.Uwp.Controls.Segmented` package.

If you're developing with _WindowsAppSDK/WinUI 3_ you should be using the `CommunityToolkit.WinUI.Controls.Segmented` package.

If you're developing with _Uno Platform (Uno.WinUI)_ you should be using the `CommunityToolkit.Uno.Controls.Segmented` package.

## WinUI Resources (UWP)

For UWP projects, the WinUI 2 reference requires you include the WinUI XAML Resources in your App.xaml file:

```xml
    <Application.Resources>
        <XamlControlsResources xmlns="using:Microsoft.UI.Xaml.Controls" />
    </Application.Resources>
```

See [Getting Started in WinUI 2](https://learn.microsoft.com/windows/apps/winui/winui2/getting-started) for more information.

## Documentation

Further documentation about these components can be found at: https://aka.ms/windowstoolkitdocs

## License

MIT

See License.md in package for more details.
