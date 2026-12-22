// Generate PDF Extraction Report (Pages, Fonts, Tables)
//
// Demonstrates how to load a PDF with Aspose.Pdf, count the number of pages, distinct fonts, and
// tables in tagged PDFs, and write a summary report to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class ExtractionReportGenerator
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string reportPath   = "ExtractionReport.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdfPath))
            {
                // 1. Number of pages processed (Aspose.Pdf uses 1‑based indexing, but Count is zero‑based)
                int pageCount = doc.Pages.Count;

                // 2. Total number of distinct fonts used in the document
                // Document.FontUtilities.GetAllFonts() returns an array of Font objects
                int fontCount = doc.FontUtilities.GetAllFonts().Length;

                // 3. Number of tables (only available in tagged PDFs)
                int tableCount = 0;
                if (doc.TaggedContent != null)
                {
                    ITaggedContent tagged = doc.TaggedContent;
                    StructureElement root = tagged.RootElement; // no cast needed
                    // Find all TableElement instances recursively
                    var tables = root.FindElements<TableElement>(true);
                    tableCount = tables.Count;
                }

                // Build the report content
                string report = $"Extraction Report{Environment.NewLine}" +
                                $"-----------------{Environment.NewLine}" +
                                $"Pages processed : {pageCount}{Environment.NewLine}" +
                                $"Distinct fonts   : {fontCount}{Environment.NewLine}" +
                                $"Tables found     : {tableCount}{Environment.NewLine}";

                // Write the report to a text file
                File.WriteAllText(reportPath, report);
                Console.WriteLine($"Report generated: {reportPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
