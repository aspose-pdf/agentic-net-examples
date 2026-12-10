// Copy Page Box Definitions to a New PDF Page
//
// Demonstrates how to create a PDF, add an empty page, copy its ArtBox, BleedBox, CropBox, MediaBox
// and TrimBox from another page, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // Added to resolve TextFragment type

class Program
{
    static void Main()
    {
        const string outputPath = "output.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a first empty page (will later receive the box values)
            Page emptyPage = doc.Pages.Add();

            // Add a second page with default size (A4) – this page provides the source box values
            Page sourcePage = doc.Pages.Add();
            // Optional: add some content to the source page so it has visible dimensions
            sourcePage.Paragraphs.Add(new TextFragment("Source page for box values"));

            // Copy the box definitions from the source page (page 2) to the empty page (page 1)
            emptyPage.ArtBox   = sourcePage.ArtBox;
            emptyPage.BleedBox = sourcePage.BleedBox;
            emptyPage.CropBox  = sourcePage.CropBox;
            emptyPage.MediaBox = sourcePage.MediaBox;
            emptyPage.TrimBox  = sourcePage.TrimBox;

            // Save the document – no SaveOptions needed because we are saving to PDF format
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF created and saved to '{outputPath}'.");
    }
}