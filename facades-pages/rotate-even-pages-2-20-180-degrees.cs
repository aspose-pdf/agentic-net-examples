// Rotate Even Pages 2‑20 by 180 Degrees
//
// Shows how to use Aspose.Pdf.Facades.PdfPageEditor to select even pages from 2 to 20 and rotate
// them 180° before saving the PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "rotated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // PdfPageEditor implements IDisposable, so wrap it in a using block.
            using (PdfPageEditor editor = new PdfPageEditor())
            {
                // Load the source PDF.
                editor.BindPdf(inputPath);

                // Select even pages from 2 to 20 (1‑based indexing).
                editor.ProcessPages = Enumerable.Range(2, 19)
                                                .Where(p => p % 2 == 0)
                                                .ToArray();

                // Rotate the selected pages by 180 degrees.
                // Rotation expects an integer: 0, 90, 180, or 270.
                editor.Rotation = 180;

                // Save the modified PDF.
                editor.Save(outputPath);
            }

            Console.WriteLine($"Rotated PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
