// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using CommunityToolkit.WinUI.Controls;
using Windows.UI;

namespace PrimitivesExperiment.Samples;

[ToolkitSampleNumericOption("DesiredColumnWidth", initial: 250, min: 50, max: 400, step: 1, Title = "DesiredColumnWidth")]
[ToolkitSampleNumericOption("ColumnSpacing", initial: 5, min: 0, max: 50, step: 1, Title = "ColumnSpacing")]
[ToolkitSampleNumericOption("RowSpacing", initial: 5, min: 0, max: 50, step: 1, Title = "RowSpacing")]

[ToolkitSample(id: nameof(StaggeredPanelSample), "StaggeredPanel", description: $"A sample for showing how to create and use a {nameof(StaggeredPanel)}.")]
public sealed partial class StaggeredPanelSample : Page
{
    public ObservableCollection<ColorItem> ColorsCollection = new();
    public Random random;

    public StaggeredPanelSample()
    {
        this.InitializeComponent();
        random = new Random(DateTime.Now.Millisecond);
        for (int i = 0; i < random.Next(100, 200); i++)
        {
            var item = new ColorItem { Index = i, Width = random.Next(50, 250), Height = random.Next(50, 250), Color = Color.FromArgb(255, (byte)random.Next(0, 255), (byte)random.Next(0, 255), (byte)random.Next(0, 255)) };
            ColorsCollection.Add(item);
        }

        // x:Bind can't be used in the ItemsPanelTemplate, so the sample options are applied to the panel when they change
        PropertyChanged += (_, _) => UpdateStaggeredPanel();
    }

    private void StaggeredPanel_Loaded(object sender, RoutedEventArgs e)
    {
        UpdateStaggeredPanel();
    }

    private void UpdateStaggeredPanel()
    {
        if (GridView.ItemsPanelRoot is StaggeredPanel panel)
        {
            panel.DesiredColumnWidth = DesiredColumnWidth;
            panel.ColumnSpacing = ColumnSpacing;
            panel.RowSpacing = RowSpacing;
        }
    }
}
