// Count Tables per PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, use TableAbsorber to detect tables on each page, and
// output the number of tables found per page.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Prepare a dictionary to store table counts per page (1‑based indexing).
            var tablesPerPage = new Dictionary<int, int>();
            for (int i = 1; i <= doc.Pages.Count; i++)
                tablesPerPage[i] = 0;

            // Use TableAbsorber (core API) to find tables on each page.
            for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
            {
                Page page = doc.Pages[pageNum];
                TableAbsorber absorber = new TableAbsorber();
                absorber.Visit(page);
                tablesPerPage[pageNum] = absorber.TableList.Count;
            }

            // Report the number of tables per page.
            Console.WriteLine("Number of tables per page:");
            for (int i = 1; i <= doc.Pages.Count; i++)
                Console.WriteLine($"Page {i}: {tablesPerPage[i]}");
        }
    }
}
