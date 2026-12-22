// Count PDF Page Graphic Elements and Export to CSV
//
// The example uses Aspose.Pdf's GraphicsAbsorber to visit the first three pages of a PDF, counts
// the graphic elements on each page, and writes the page number and element count to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Vector;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputCsv = "page_element_counts.csv";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Prepare CSV file with header
        using (var writer = new StreamWriter(outputCsv, false))
        {
            writer.WriteLine("Page,ElementCount");

            // Open PDF document
            using (var doc = new Document(inputPdf))
            {
                // Ensure we do not exceed the actual page count
                int maxPage = Math.Min(3, doc.Pages.Count);

                for (int i = 1; i <= maxPage; i++)
                {
                    Page page = doc.Pages[i];

                    // Absorb graphics objects on the current page
                    using (var absorber = new GraphicsAbsorber())
                    {
                        absorber.Visit(page);
                        int elementCount = absorber.Elements.Count;

                        // Write result to CSV
                        writer.WriteLine($"{i},{elementCount}");
                    }
                }
            }
        }

        Console.WriteLine($"Element counts written to '{outputCsv}'.");
    }
}
