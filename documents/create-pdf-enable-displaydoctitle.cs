// Create a PDF, add a page, set document.DisplayDocTitle true, and save as TitleDisplayedNew.pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "TitleDisplayedNew.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            doc.Pages.Add();

            // Set the flag to display the document title in PDF viewers
            doc.DisplayDocTitle = true;

            // Save the document as a PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}