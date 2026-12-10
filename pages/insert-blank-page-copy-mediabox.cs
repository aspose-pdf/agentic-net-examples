// Insert Blank Page and Copy MediaBox from Another Page
//
// Demonstrates how to add an empty page to a PDF, copy the MediaBox dimensions from an existing
// page (page 5), and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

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

        // Open the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Insert a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Retrieve page 5 (1‑based indexing) to copy its MediaBox
            Page sourcePage = doc.Pages[5];

            // Assign the MediaBox of the new page to match page 5
            newPage.MediaBox = new Aspose.Pdf.Rectangle(
                sourcePage.MediaBox.LLX,
                sourcePage.MediaBox.LLY,
                sourcePage.MediaBox.URX,
                sourcePage.MediaBox.URY);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}