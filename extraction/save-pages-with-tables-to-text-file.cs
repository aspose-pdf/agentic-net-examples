// Save Pages Containing Tables to a Text File
//
// The example loads a PDF, uses Aspose.Pdf's TableAbsorber to detect tables on each page, and
// writes the page numbers that contain at least one table to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Text; // TableAbsorber resides here

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "PagesWithTables.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        var pagesWithTables = new List<string>();

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // TableAbsorber extracts tables from a single page
                TableAbsorber absorber = new TableAbsorber();
                absorber.Visit(page); // process the page

                // If any tables were found, record the page number
                if (absorber.TableList != null && absorber.TableList.Count > 0)
                {
                    pagesWithTables.Add(i.ToString());
                }
            }
        }

        // Save the list of page numbers (one per line) to a text file
        File.WriteAllLines(outputPath, pagesWithTables);
        Console.WriteLine($"Pages with tables saved to '{outputPath}'.");
    }
}