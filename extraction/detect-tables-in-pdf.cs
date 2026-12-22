// Detect Tables in PDF Pages with TableAbsorber
//
// Shows how to use Aspose.Pdf's TableAbsorber to detect tables on each page of a PDF and report the
// count per page.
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // TableAbsorber detects tables on a page and stores them in TableList
            TableAbsorber absorber = new TableAbsorber();

            // Iterate pages using 1‑based indexing (Aspose.Pdf uses 1‑based page numbers)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                absorber.Visit(page); // Detect tables on this page and populate TableList
            }

            // Build a lookup of page number -> table count using the AbsorbedTable type
            var tablesPerPage = new Dictionary<int, int>();
            foreach (AbsorbedTable table in absorber.TableList) // table is of type AbsorbedTable
            {
                int pageNum = table.PageNum; // Correct property name
                if (!tablesPerPage.ContainsKey(pageNum))
                    tablesPerPage[pageNum] = 0;
                tablesPerPage[pageNum]++;
            }

            // Report the number of tables detected on each page
            for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
            {
                int count = tablesPerPage.ContainsKey(pageNum) ? tablesPerPage[pageNum] : 0;
                Console.WriteLine($"Page {pageNum}: {count} table(s) detected.");
            }
        }
    }
}
