using System;
using System.Collections.Generic;
using System.Linq;
using ExcelClone.Io;
using ExcelClone.Models;

namespace ExcelClone.Rendering;

internal static class TableRenderer
{
    private const int CellWidth = 15;

    private const int BorderSegmentWidth =
        CellWidth + 2;

    private const ConsoleColor HeaderBorderColor =
        ConsoleColor.Cyan;

    public static void Render(
        Table table,
        int activeRow,
        int activeColumn,
        string? editingValue,
        bool editing,
        bool operationFocus,
        int activeOperation,
        string? operationResult)
    {
        Terminal.ResetColor();

        // ========================================
        // HEADER
        // ========================================

        Terminal.ForegroundColor =
            HeaderBorderColor;

        Terminal.WriteLine(
            BuildTopBorder(
                table.ColumnCount));

        Terminal.ResetColor();

        RenderHeaderRow(
            table,
            operationFocus
                ? -1
                : activeRow,
            activeColumn,
            editingValue,
            editing);

        Terminal.ForegroundColor =
            HeaderBorderColor;

        Terminal.WriteLine(
            BuildBottomBorder(
                table.ColumnCount));

        Terminal.ResetColor();

        // ========================================
        // DATA
        // ========================================

        Terminal.WriteLine(
            BuildTopBorder(
                table.ColumnCount));

        for (int dataRow = 0;
             dataRow < table.DataRowCount;
             dataRow++)
        {
            int displayRow =
                dataRow + 1;

            RenderDataRow(
                table,
                dataRow,
                displayRow,
                operationFocus
                    ? -1
                    : activeRow,
                activeColumn,
                editingValue,
                editing);

            if (dataRow <
                table.DataRowCount - 1)
            {
                RenderDataMiddleBorder(
                    table.ColumnCount);
            }
        }

        RenderDataBottomBorder(
            table.ColumnCount);

        // ========================================
        // OPERATIONS
        // ========================================

        OperationRenderer.Render(
            table,
            operationFocus
                ? activeColumn
                : -1,
            activeOperation,
            operationResult);

        Terminal.ResetColor();
    }

    // ============================================
    // HEADER
    // ============================================

    private static void RenderHeaderRow(
        Table table,
        int activeRow,
        int activeColumn,
        string? editingValue,
        bool editing)
    {
        Terminal.ForegroundColor =
            HeaderBorderColor;

        Terminal.Write(
            "│");

        Terminal.ResetColor();

        for (int column = 0;
             column < table.ColumnCount;
             column++)
        {
            bool active =
                activeRow == 0 &&
                activeColumn == column;

            string header =
                table.GetHeader(
                    column);

            bool hasHeader =
                !string.IsNullOrEmpty(
                    header);

            if (active &&
                editing &&
                editingValue != null)
            {
                header =
                    editingValue;

                hasHeader =
                    !string.IsNullOrEmpty(
                        header);
            }

            if (!hasHeader &&
                !(active && editing))
            {
                header =
                    $"Header {column + 1}";
            }

            RenderHeaderCellContent(
                header,
                active,
                !hasHeader &&
                !(active && editing));

            if (column <
                table.ColumnCount - 1)
            {
                Terminal.ForegroundColor =
                    HeaderBorderColor;

                Terminal.Write(
                    "│");

                Terminal.ResetColor();
            }
        }

        Terminal.ForegroundColor =
            HeaderBorderColor;

        Terminal.WriteLine(
            "│");

        Terminal.ResetColor();
    }

    private static void RenderHeaderCellContent(
        string value,
        bool active,
        bool placeholder)
    {
        string marker =
            active
                ? "> "
                : string.Empty;

        string content =
            Fit(
                value,
                CellWidth -
                marker.Length);

        string text =
            (marker + content)
            .PadRight(
                CellWidth);

        Terminal.Write(
            " ");

        Terminal.ForegroundColor =
            placeholder &&
            !active
                ? ConsoleColor.DarkGray
                : ConsoleColor.White;

        Terminal.Write(
            text);

        Terminal.ResetColor();

        Terminal.Write(
            " ");
    }

    // ============================================
    // DATA
    // ============================================

    private static void RenderDataRow(
        Table table,
        int dataRow,
        int displayRow,
        int activeRow,
        int activeColumn,
        string? editingValue,
        bool editing)
    {
        Terminal.ResetColor();

        Terminal.Write(
            "│");

        for (int column = 0;
             column < table.ColumnCount;
             column++)
        {
            ICell cell =
                table.GetDataCell(
                    dataRow,
                    column);

            bool active =
                activeRow == displayRow &&
                activeColumn == column;

            string value =
                active &&
                editing &&
                editingValue != null
                    ? editingValue
                    : cell.DisplayValue;

            RenderDataCellContent(
                value,
                active);

            if (column <
                table.ColumnCount - 1)
            {
                Terminal.Write(
                    "│");
            }
        }

        Terminal.WriteLine(
            "│");

        Terminal.ResetColor();
    }

    private static void RenderDataCellContent(
        string value,
        bool active)
    {
        string marker =
            active
                ? "> "
                : string.Empty;

        string content =
            Fit(
                value,
                CellWidth -
                marker.Length);

        string text =
            (marker + content)
            .PadRight(
                CellWidth);

        Terminal.Write(
            " " +
            text +
            " ");
    }

    // ============================================
    // BORDERS
    // ============================================

    private static void RenderDataMiddleBorder(
        int columnCount)
    {
        Terminal.ResetColor();

        Terminal.WriteLine(
            BuildMiddleBorder(
                columnCount));
    }

    private static void RenderDataBottomBorder(
        int columnCount)
    {
        Terminal.ResetColor();

        Terminal.WriteLine(
            BuildBottomBorder(
                columnCount));
    }

    private static string BuildTopBorder(
        int columnCount)
    {
        string segment =
            new string(
                '─',
                BorderSegmentWidth);

        return
            "┌" +
            string.Join(
                "┬",
                Enumerable.Repeat(
                    segment,
                    columnCount)) +
            "┐";
    }

    private static string BuildMiddleBorder(
        int columnCount)
    {
        string segment =
            new string(
                '─',
                BorderSegmentWidth);

        return
            "├" +
            string.Join(
                "┼",
                Enumerable.Repeat(
                    segment,
                    columnCount)) +
            "┤";
    }

    private static string BuildBottomBorder(
        int columnCount)
    {
        string segment =
            new string(
                '─',
                BorderSegmentWidth);

        return
            "└" +
            string.Join(
                "┴",
                Enumerable.Repeat(
                    segment,
                    columnCount)) +
            "┘";
    }

    private static string Fit(
        string value,
        int width)
    {
        if (value.Length <= width)
        {
            return value;
        }

        if (width <= 3)
        {
            return value[..width];
        }

        return
            value[..(width - 3)] +
            "...";
    }
}