// Insert Empty Page and Copy TrimBox/ArtBox from Another Page
//
// Demonstrates how to insert a new empty page at a specific position in a PDF and assign its
// TrimBox and ArtBox values from an existing page, then save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Core Aspose.Pdf namespace
using Aspose.Pdf.LogicalStructure; // Not needed here but kept for completeness

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the source page (33) exists
            if (doc.Pages.Count < 33)
            {
                Console.Error.WriteLine("The document does not contain page 33.");
                return;
            }

            // Retrieve page 33 to copy its TrimBox and ArtBox
            Page sourcePage = doc.Pages[33]; // 1‑based indexing

            // Insert a new empty page at index 8 (1‑based). The Insert method creates the page.
            Page newPage = doc.Pages.Insert(8);

            // Assign TrimBox and ArtBox from page 33
            newPage.TrimBox = new Rectangle(
                sourcePage.TrimBox.LLX,
                sourcePage.TrimBox.LLY,
                sourcePage.TrimBox.URX,
                sourcePage.TrimBox.URY);

            newPage.ArtBox = new Rectangle(
                sourcePage.ArtBox.LLX,
                sourcePage.ArtBox.LLY,
                sourcePage.ArtBox.URX,
                sourcePage.ArtBox.URY);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
