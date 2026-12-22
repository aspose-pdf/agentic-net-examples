// Export Tables Intersecting Square Annotations to CSV
//
// The example extracts tables that intersect SquareAnnotation regions on each PDF page and saves
// each table as a separate CSV file (RegionTable1.csv, RegionTable2.csv, …).
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

class ExportTablesInAnnotationRegions
{
    // Check if two rectangles intersect
    static bool Intersects(Rectangle a, Rectangle b)
    {
        return a.LLX < b.URX && a.URX > b.LLX && a.LLY < b.URY && a.URY > b.LLY;
    }

    // Write an absorbed table to CSV
    static void WriteTableToCsv(AbsorbedTable table, StreamWriter writer)
    {
        foreach (var row in table.RowList)
        {
            var cells = new List<string>();
            foreach (var cell in row.CellList)
            {
                // Concatenate all text fragments inside the cell
                string cellText = string.Join(" ", cell.TextFragments.Select(tf => tf.Text));
                cells.Add(cellText);
            }
            writer.WriteLine(string.Join(",", cells));
        }
    }

    static void Main()
    {
        const string inputPath = "input.pdf";
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        int csvCounter = 1;

        using (Document doc = new Document(inputPath))
        {
            // Iterate through each page
            foreach (Page page in doc.Pages)
            {
                // Collect SquareAnnotations on this page
                var squares = page.Annotations.OfType<SquareAnnotation>().ToList();
                if (!squares.Any()) continue;

                // Absorb tables on the current page
                var absorber = new TableAbsorber();
                absorber.Visit(page);
                if (!absorber.TableList.Any()) continue;

                // For each annotation, check intersecting tables
                foreach (var square in squares)
                {
                    Rectangle annotRect = square.Rect;

                    foreach (var absorbedTable in absorber.TableList)
                    {
                        Rectangle tableRect = absorbedTable.Rectangle;
                        if (Intersects(annotRect, tableRect))
                        {
                            string csvPath = $"RegionTable{csvCounter}.csv";
                            using (var writer = new StreamWriter(csvPath))
                            {
                                WriteTableToCsv(absorbedTable, writer);
                            }
                            Console.WriteLine($"Exported table to {csvPath}");
                            csvCounter++;
                        }
                    }
                }
            }
        }
    }
}
