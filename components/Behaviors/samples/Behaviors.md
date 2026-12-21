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

## Creating custom behaviors

To create a behavior that can only do its work while its element is loaded (because it needs the element's ancestors, size or composition visual), derive from `LoadedDependentBehavior<T>` from the `Microsoft.Xaml.Behaviors.*` packages. Set things up in `OnAssociatedObjectLoaded` and release them in `OnAssociatedObjectUnloaded`. The two are always called in pairs, including when the element is already loaded when the behavior is attached, and when the behavior is detached while its element is loaded.

To create a trigger that runs its actions when an event is raised, derive from `EventTrigger<TSource>` and subscribe to the event in `RegisterEvent`, using `OnEvent` as the handler.

> [!NOTE]
> The Toolkit's `BehaviorBase<T>` was removed in favor of these types. If you derived from it:
> - Move the code from `OnAssociatedObjectLoaded`/`OnAssociatedObjectUnloaded` to the overrides with the same names in `LoadedDependentBehavior<T>` (where `T` must be a `FrameworkElement`).
> - Move the code from `Initialize`/`Uninitialize` either to `OnAssociatedObjectLoaded`/`OnAssociatedObjectUnloaded`, or, if it doesn't need the element to be loaded, to `OnAttached`/`OnDetaching` on `Behavior<T>`. If `Initialize` could fail until the element had a size, retry it from a `SizeChanged` handler that you subscribe in `OnAssociatedObjectLoaded`.
> - `OnAttached` and `OnDetaching` are sealed in `LoadedDependentBehavior<T>`.

## KeyDownTriggerBehavior

A behavior that listens to a key press event on the associated UIElement and triggers the set of actions.

> [!Sample KeyDownTriggerBehaviorSample]

## AutoSelectBehavior

The AutoSelectBehavior automatically selects the entire content of its associated TextBox when it is loaded.

> [!Sample AutoSelectBehaviorSample]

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
