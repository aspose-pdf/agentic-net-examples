// Add Rotated Page Number Stamps to PDF
//
// Demonstrates loading a PDF, iterating through all pages, creating a TextStamp with a 45° rotation
// for the page number, and saving the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "numRotated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document pdfDocument = new Document(inputPath);

        // Iterate over all pages and add a rotated page‑number stamp
        for (int pageIndex = 1; pageIndex <= pdfDocument.Pages.Count; pageIndex++)
        {
            // Create a TextStamp that contains the page number
            TextStamp pageNumberStamp = new TextStamp(pageIndex.ToString())
            {
                // Position the stamp (center‑bottom of the page)
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Bottom,
                BottomMargin        = 20,
                // Rotate the stamp 45 degrees around its centre
                RotateAngle = 45f
            };

            // Configure the appearance via the read‑only TextState object
            pageNumberStamp.TextState.FontSize = 12;
            pageNumberStamp.TextState.FontStyle = FontStyles.Bold;
            // Optional: make the number more visible, e.g. set colour
            // pageNumberStamp.TextState.ForegroundColor = Color.Black;

            // Add the stamp to the current page
            pdfDocument.Pages[pageIndex].AddStamp(pageNumberStamp);
        }

        // Save the stamped PDF
        pdfDocument.Save(outputPath);

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
