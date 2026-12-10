// Rotate Specific PDF Pages to 90 Degrees
//
// Demonstrates loading a PDF with Aspose.Pdf, rotating pages 2 and 6 by 90 degrees clockwise, and
// saving the result as a new file.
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
        const string outputPath = "MultipleRotated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 6 pages before attempting rotation
            if (doc.Pages.Count >= 6)
            {
                // Rotate page 2 by 90 degrees clockwise
                doc.Pages[2].Rotate = Rotation.on90;

                // Rotate page 6 by 90 degrees clockwise
                doc.Pages[6].Rotate = Rotation.on90;
            }
            else
            {
                Console.Error.WriteLine("The document does not contain enough pages to rotate pages 2 and 6.");
                return;
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Pages rotated and saved to '{outputPath}'.");
    }
}
