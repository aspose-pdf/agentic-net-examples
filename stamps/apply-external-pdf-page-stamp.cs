// Apply External PDF Page Stamp to a PDF
//
// Demonstrates loading a PDF, creating a PdfPageStamp from another PDF, setting its height, adding
// it to the first page, and saving the result.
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

        // Verify that the source files exist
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

        // Load the main PDF document
        using (Document doc = new Document(inputPdf))
        // Load the PDF that provides the stamp page
        using (Document stampDoc = new Document(stampPdf))
        {
            // Create a PdfPageStamp from the first page of the stamp PDF
            PdfPageStamp pageStamp = new PdfPageStamp(stampDoc.Pages[1]);

            // Set the desired height of the stamp (width scales proportionally)
            pageStamp.Height = 100; // height in points

            // Add the stamp to the first page of the main document (1‑based indexing)
            doc.Pages[1].AddStamp(pageStamp);

            // Save the modified document
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved to '{outputPdf}'.");
    }
}
