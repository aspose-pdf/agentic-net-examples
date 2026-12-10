// Add Rotated Square Page to PDF
//
// Loads an existing PDF, adds a new 300 × 300 point page, rotates it 90° clockwise, and saves the
// result as SquareRotated.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "SquareRotated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Add a new page at the end of the document
            Page newPage = doc.Pages.Add();

            // Set the page size to 300x300 points
            newPage.SetPageSize(300, 300);

            // Rotate the page 90 degrees clockwise using the correct API
            newPage.Rotate = Rotation.on90;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved rotated square page to '{outputPath}'.");
    }
}
