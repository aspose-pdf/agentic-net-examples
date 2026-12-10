// Rotate Page 12 of a PDF by 90 Degrees
//
// Demonstrates loading a PDF with Aspose.Pdf, rotating the 12th page 90 degrees clockwise, and
// saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "rotated12_90.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document.
            Document pdf = new Document(inputPath);

            // Ensure the document has at least 12 pages.
            if (pdf.Pages.Count < 12)
            {
                Console.Error.WriteLine("The PDF does not contain page 12.");
                return;
            }

            // Rotate page 12 by 90 degrees clockwise.
            pdf.Pages[12].Rotate = Rotation.on90; // Rotation enum values: on0, on90, on180, on270

            // Save the rotated PDF.
            pdf.Save(outputPath);

            Console.WriteLine($"Page 12 rotated and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
