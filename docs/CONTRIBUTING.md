# Contributing to the Windows Community Toolkit

We welcome bug reports, fixes, documentation, samples, and feature proposals. This guide explains where to start and how to get a change reviewed.

## Choose the right path

### I have a question

Use [GitHub Discussions Q&A](https://github.com/CommunityToolkit/Windows/discussions/categories/q-a) for usage questions, and search existing discussions first. You can also join the [Windows App Community Discord server](https://windowsappcommunity.com/discord). Please do not open a GitHub issue for a question.

### I found a bug

1. Search [existing issues](https://github.com/CommunityToolkit/Windows/issues) to see whether it has already been reported.
2. If it is new, use the [bug report form](https://github.com/CommunityToolkit/Windows/issues/new?template=bug.yml). Include the Toolkit version, target framework, device and OS, SDK or Visual Studio version, expected and actual behavior, and steps or a small project that reproduces the problem.
3. If you are unsure whether the behavior is a Toolkit bug, ask in [Discussions Q&A](https://github.com/CommunityToolkit/Windows/discussions/categories/q-a) first.
4. If you want to fix it, say so in the issue form or discussion and wait until a maintainer assigns the issue to you before opening a PR.

The issue form routes platform-specific problems to the right project. For issues in Windows App SDK, see [Windows App SDK](https://aka.ms/windowsappsdk); for issues specific to Uno on non-Windows platforms, see [Uno Platform](https://github.com/unoplatform/uno).

### I want to propose a feature

Search or start a discussion in [Windows Community Toolkit Labs](https://github.com/CommunityToolkit/Labs-Windows/discussions?discussions_q=category%3AExperiments+category%3AIdeas+category%3AProposals). Describe the problem, who would benefit, and the behavior you have in mind. Wait for maintainer feedback and approval before implementing a new feature. Link the approval discussion in the PR.

### I want to work on an existing issue

Start with issues labeled [good first issue](https://github.com/CommunityToolkit/Windows/labels/good%20first%20issue) or [help wanted](https://github.com/CommunityToolkit/Windows/labels/help%20wanted). Read the discussion, ask questions if the scope is unclear, and request assignment before you begin. Keep one issue per PR unless the changes are closely related.

### I want to improve documentation or samples

Toolkit component documentation and samples live under `components/<Component>/samples/`. Small documentation or typo fixes can be submitted as a PR without an assigned issue. For larger documentation changes, new samples, or component work, first open or get assigned an issue so maintainers can agree on the scope.

The sample index is generated. If you change component documentation, sample XAML, or sample code, follow the [sample index guide](../catalog/README.md) and regenerate `catalog/toolkit-samples.json` with the change. Do not edit the generated file by hand.

## Set up your workspace

Follow the [Quick Start](https://github.com/CommunityToolkit/Windows/wiki/Quick-Start) to set up your development workspace.

## Open a pull request

Follow the [Create and Submit Pull Request](https://github.com/CommunityToolkit/Windows/wiki/Create-and-Submit-PullRequest) guide to create and submit a pull request.

## Code of conduct

This project has adopted the code of conduct defined by the [Contributor Covenant](http://contributor-covenant.org/)
to clarify expected behavior in our community.
For more information see the [.NET Foundation Code of Conduct](../CODE_OF_CONDUCT.md).
