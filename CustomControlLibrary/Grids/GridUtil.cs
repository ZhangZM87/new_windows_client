using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace CustomControlLibrary.Grids;

public static class GridUtil
{
    /// <summary>
    ///     grid 自动填充两列
    /// </summary>
    /// <param name="grid">grid</param>
    /// <param name="type">类型</param>
    /// <param name="num">控件数量</param>
    public static void SelfAdaptionByGrid(Grid grid, List<UserControl> itemControls)
    {
        grid.Children.Clear();
        grid.ColumnDefinitions.Clear();
        grid.RowDefinitions.Clear();
        var column = 2;
        var num = itemControls.Count;
        if (num > 0)
        {
            var even = num % column == 0;
            for (var i = 0; i < num; i++)
            {
                var itemControl = itemControls[i];
                itemControl.HorizontalAlignment = HorizontalAlignment.Stretch;
                itemControl.VerticalAlignment = VerticalAlignment.Stretch;

                if (i % column == 0) grid.RowDefinitions.Add(new RowDefinition());
                grid.Children.Add(itemControl);
            }

            switch (num)
            {
                case 2:
                    grid.RowDefinitions.Add(new RowDefinition());
                    //grid.RowDefinitions.Add(new RowDefinition());
                    Grid.SetRow(grid.Children[0], 0);
                    Grid.SetColumn(grid.Children[0], 0);
                    Grid.SetRow(grid.Children[1], 1);
                    Grid.SetColumn(grid.Children[0], 0);
                    return;
                case > 1:
                    grid.ColumnDefinitions.Add(new ColumnDefinition());
                    grid.ColumnDefinitions.Add(new ColumnDefinition());
                    break;
                default:
                {
                    var first = grid.Children[0];
                    Grid.SetRow(first, 0);
                    Grid.SetColumn(first, 0);
                    Grid.SetColumnSpan(first, column);
                    //if (grid.Parent is Control control)
                    //{
                    //    grid.Height = control.Height;
                    //}
                    if (first is UserControl userControl) userControl.Height = grid.Height;
                    return;
                }
            }


            var rowNum = 0;
            var index = 0;
            if (!even)
            {
                Grid.SetRow(grid.Children[0], 0);
                Grid.SetColumn(grid.Children[0], 0);
                Grid.SetColumnSpan(grid.Children[0], column);
                rowNum = 1;
                index = 1;
            }

            for (var i = index; i < grid.Children.Count; i += column)
            {
                for (var j = 0; j < column; j++) setRowColumn(grid.Children[i + j], rowNum, j);
                rowNum++;
            }
        }

        var rowCount = grid.RowDefinitions.Count;
        var height = grid.Height / rowCount;

        foreach (var item in grid.Children)
            if (item is UserControl control)
                control.Height = height;

        void setRowColumn(UIElement element, int rowNum, int columnNum)
        {
            Grid.SetRow(element, rowNum);
            Grid.SetColumn(element, columnNum);
        }
    }
}