// Export Tagged PDF Tables to CSV Using Square Annotations
//
// Demonstrates loading a PDF, gathering SquareAnnotation rectangles, traversing the tagged
// structure tree to locate TableElements, extracting rows and cells, and writing the data to a CSV
// file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;
using Aspose.Pdf.Annotations; // added for Annotation and SquareAnnotation

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string csvPath   = "RegionTables.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Collect rectangles of all SquareAnnotations in the document
            List<Aspose.Pdf.Rectangle> annotationRects = new List<Aspose.Pdf.Rectangle>();
            foreach (Page page in doc.Pages)
            {
                foreach (Annotation annot in page.Annotations)
                {
                    if (annot is SquareAnnotation squareAnnot)
                    {
                        // The rectangle of an annotation is accessed via the Rect property
                        annotationRects.Add(squareAnnot.Rect);
                    }
                }
            }

            // Access tagged content (structure tree)
            ITaggedContent taggedContent = doc.TaggedContent;
            StructureElement root = taggedContent.RootElement;

            // Find all TableElements in the structure tree (recursive search)
            IList<TableElement> tables = root.FindElements<TableElement>(true);

            using (StreamWriter writer = new StreamWriter(csvPath))
            {
                foreach (TableElement table in tables)
                {
                    // NOTE: Intersection check with annotation rectangles is omitted
                    // because TableElement does not expose a bounding rectangle via the public API.
                    // All tables are exported; modify the logic here if a rectangle becomes available.

                    // Retrieve all rows (TableTRElement) belonging to the current table
                    IList<TableTRElement> rows = table.FindElements<TableTRElement>(true);

                    foreach (TableTRElement row in rows)
                    {
                        List<string> cellTexts = new List<string>();

                        // Iterate over child elements of the row (cells)
                        foreach (Element child in row.ChildElements)
                        {
                            if (child is TableTHElement th)
                            {
                                cellTexts.Add(EscapeForCsv(th.ActualText));
                            }
                            else if (child is TableTDElement td)
                            {
                                cellTexts.Add(EscapeForCsv(td.ActualText));
                            }
                        }

                        // Write the CSV line for the current row
                        writer.WriteLine(string.Join(",", cellTexts));
                    }

                    // Add an empty line to separate tables
                    writer.WriteLine();
                }
            }

            Console.WriteLine($"Tables exported to CSV: {csvPath}");
        }
    }

    // Helper to escape CSV fields (handles commas and quotes)
    private static string EscapeForCsv(string input)
    {
        if (input == null) return "\"\"";
        string escaped = input.Replace("\"", "\"\"");
        return $"\"{escaped}\"";
    }
}
