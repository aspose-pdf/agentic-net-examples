// Add PDF Page Stamp from External PDF to Specific Page
//
// Demonstrates loading a PDF, creating a PdfPageStamp from another PDF, setting its height and
// background, applying it to page 13, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";   // PDF to be stamped
        const string stampPdfPath = "stamp.pdf";   // PDF containing the page to use as a stamp
        const string outputPdfPath = "output.pdf"; // Resulting PDF

        // Verify that source files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Source PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(stampPdfPath))
        {
            Console.Error.WriteLine($"Stamp PDF not found: {stampPdfPath}");
            return;
        }

        // Load the document to be modified
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the target page (13) exists
            if (doc.Pages.Count < 13)
            {
                Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages; page 13 does not exist.");
                return;
            }

            // Load the PDF that provides the stamp page
            using (Document stampDoc = new Document(stampPdfPath))
            {
                if (stampDoc.Pages.Count == 0)
                {
                    Console.Error.WriteLine("Stamp PDF contains no pages.");
                    return;
                }

                // Create a PdfPageStamp from the first page of the stamp document
                PdfPageStamp pageStamp = new PdfPageStamp(stampDoc.Pages[1]);

                // Configure the stamp
                pageStamp.Height = 100;          // Example height (points)
                pageStamp.Background = false;   // Do not render as background

                // Add the stamp to page 13
                doc.Pages[13].AddStamp(pageStamp);
            }

            // Save the modified document
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdfPath}'.");
    }
}
