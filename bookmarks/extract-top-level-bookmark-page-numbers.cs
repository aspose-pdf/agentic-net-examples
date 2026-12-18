// Extract Top-Level Bookmark Page Numbers from PDF
//
// Loads a PDF, iterates its top‑level bookmarks, retrieves each bookmark's destination page number,
// and writes the numbers to a text file without modifying the PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Bookmarks), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string pdfPath = "sample.pdf";
        const string outputPath = "top_pages.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // List to hold the page numbers of top‑level bookmarks
            List<string> lines = new List<string>();

            // Document.Outlines contains the top‑level outline items (bookmarks)
            foreach (OutlineItemCollection item in doc.Outlines)
            {
                int pageNumber = -1;

                // Destination may be null; when present it is an IAppointment implementation.
                // The most common concrete type is XYZExplicitDestination which exposes PageNumber.
                if (item.Destination is XYZExplicitDestination xyz)
                {
                    pageNumber = xyz.PageNumber;
                }
                else if (item.Destination is FitExplicitDestination fit)
                {
                    // Fit destinations also have a PageNumber property.
                    pageNumber = fit.PageNumber;
                }
                // Add more casts here if other destination types are expected.

                // Record the page number or a placeholder if not set
                lines.Add(pageNumber > 0 ? pageNumber.ToString() : "NoPage");
            }

            // Write the collected page numbers to a text file
            File.WriteAllLines(outputPath, lines);
        }

        Console.WriteLine($"Top‑level bookmark page numbers saved to '{outputPath}'.");
    }
}
