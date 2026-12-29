---
title: Behaviors
author: Arlodotexe
description: A behavior is a class that attaches to a XAML control and invokes an Action when triggered. 
keywords: Behaviors
dev_langs:
  - csharp
category: Xaml
subcategory: Behaviors
discussion-id: 0
issue-id: 0
icon: Assets/Behaviors.png
---

The `Microsoft.Xaml.Behaviors.*` packages contains several useful triggers and actions, and the Windows Community Toolkit provides even more.

See also [XamlBehaviors Wiki](https://github.com/Microsoft/XamlBehaviors/wiki)

## Trimming and Native AOT

`EventTriggerBehavior`, `DataTriggerBehavior`, `ChangePropertyAction` and `CallMethodAction` use reflection, so they aren't safe to use in apps that are trimmed or published with Native AOT. Use these types from the `Microsoft.Xaml.Behaviors.*` packages instead:

- A typed trigger for the event, such as `ClickTriggerBehavior`, `LoadedTriggerBehavior` or `PointerEnteredTriggerBehavior`.
- `ChangeDependencyPropertyAction` to set a property:
  - Set `DependencyProperty` with `x:Bind`, naming the type with a prefix, such as `{x:Bind muxc:TextBlock.ForegroundProperty}` where `muxc` is `using:Microsoft.UI.Xaml.Controls`. On UWP, use a prefix for the XAML presentation namespace instead, which Uno doesn't support, so XAML shared between UWP and Uno sets both with [conditional namespaces](https://platform.uno/docs/articles/platform-specific-xaml.html), as the samples do. There, `win` maps to the action's namespace (`using:Microsoft.Xaml.Interactivity`) rather than the presentation namespace.
  - `Value` isn't converted, so give it an object of the property type, such as `<SolidColorBrush Color="Purple" />` or `<Visibility>Collapsed</Visibility>`.
  - The target must have the property, or the app fails. Set `TargetObject` when the element the action is attached to doesn't have it.
- `InvokeCommandAction` to run a command. To only call a method when a control raises an event, a plain event handler is simpler.

## Creating custom behaviors

To create a behavior that can only do its work while its element is loaded (because it needs the element's ancestors, size or composition visual), derive from `LoadedDependentBehavior<T>` from the `Microsoft.Xaml.Behaviors.*` packages. Set things up in `OnAssociatedObjectLoaded` and release them in `OnAssociatedObjectUnloaded`. Both receive the element the behavior is attached to, and you must implement both. The two are always called in pairs, including when the element is already loaded when the behavior is attached, and when the behavior is detached while its element is loaded. Elsewhere, such as in a property changed callback, check `IsAssociatedObjectLoaded` to know whether there is anything to update.

To create a trigger that runs its actions when an event is raised, derive from `EventTrigger<TSource>` and subscribe to the event in `RegisterEvent`, using `OnEvent` as the handler.

> [!NOTE]
> The Toolkit's `BehaviorBase<T>` was removed in favor of these types. If you derived from it:
> - Move the code from `OnAssociatedObjectLoaded`/`OnAssociatedObjectUnloaded` to the overrides with the same names in `LoadedDependentBehavior<T>` (where `T` must be a `FrameworkElement`). These take the element as a parameter.
> - Move the code from `Initialize`/`Uninitialize` either to `OnAssociatedObjectLoaded`/`OnAssociatedObjectUnloaded`, or, if it doesn't need the element to be loaded, to `OnAttached`/`OnDetaching` on `Behavior<T>`. If `Initialize` could fail until the element had a size, retry it from a `SizeChanged` handler that you subscribe in `OnAssociatedObjectLoaded`.
> - `OnAttached` and `OnDetaching` are sealed in `LoadedDependentBehavior<T>`.
>
> `ViewportBehavior` and `HeaderBehaviorBase` derive from `LoadedDependentBehavior<FrameworkElement>` too, so if you derived from them and override `OnAssociatedObjectLoaded`/`OnAssociatedObjectUnloaded`, add the element parameter to your overrides and keep calling the base implementations.

## KeyDownTriggerBehavior

A behavior that listens to a key press event on the associated UIElement and triggers the set of actions.

> [!Sample KeyDownTriggerBehaviorSample]

## AutoSelectBehavior

The AutoSelectBehavior automatically selects the entire content of its associated TextBox when it is loaded.

> [!Sample AutoSelectBehaviorSample]

## SelectTextOnFocusBehavior

The SelectTextOnFocusBehavior automatically selects the entire content of its associated TextBox when it receives focus.

> [!Sample SelectTextOnFocusBehaviorSample]

## ViewportBehavior

This behavior allows you to listen an element enter or exit the ScrollViewer viewport.

> [!Sample ViewportBehaviorSample]

## FocusBehavior

Of the given targets, this behavior sets the focus on the first control which accepts it.

A control only receives focus if it is enabled and loaded into the visual tree:
> [!Sample FocusBehaviorButtonSample]

Empty lists do not receive focus:
> [!Sample FocusBehaviorListSample]

## NavigateToUriAction

This behavior allows you to define a Uri in XAML, similar to a `Hyperlink` or `HyperlinkButton`. This allows you to use a `Button` and still define the Uri in XAML without wiring up the `Click` event in code-behind, or restyling a `HyperlinkButton`.

> [!Sample NavigateToUriActionSample]
