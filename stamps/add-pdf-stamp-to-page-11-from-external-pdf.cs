// Add PDF Stamp to Page 11 from External PDF
//
// Shows how to load a PDF, create a PdfPageStamp from another PDF, set it to appear in front of the
// page content, apply it to page 11, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string stampPdf = "stamp.pdf";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampPdf))
        {
            Console.Error.WriteLine($"Stamp PDF not found: {stampPdf}");
            return;
        }

        // Load the target PDF
        using (Document doc = new Document(inputPdf))
        {
            // Load the PDF that will be used as a stamp
            using (Document stampDoc = new Document(stampPdf))
            {
                // Ensure the target document has at least 11 pages (1‑based indexing)
                if (doc.Pages.Count >= 11)
                {
                    Page targetPage = doc.Pages[11];

                    // Create a PdfPageStamp from the first page of the stamp PDF
                    PdfPageStamp pageStamp = new PdfPageStamp(stampDoc.Pages[1])
                    {
                        // false = stamp is placed in front of existing page content
                        Background = false
                    };

                    // Apply the stamp to the target page
                    targetPage.AddStamp(pageStamp);
                }
                else
                {
                    Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages; cannot stamp page 11.");
                    return;
                }
            }

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
