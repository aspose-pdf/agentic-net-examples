// Add Custom Sized Blank Page to PDF
//
// Demonstrates loading an existing PDF, adding a new blank page, setting its dimensions to 500 ×
// 700 points, and saving the result as CustomBlank.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";          // existing PDF to load
        const string outputPath = "CustomBlank.pdf";   // result file

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Set the page size to 500 x 700 points
            // Aspose.Pdf uses points (1 point = 1/72 inch)
            newPage.SetPageSize(500, 700);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with custom blank page: {outputPath}");
    }
}