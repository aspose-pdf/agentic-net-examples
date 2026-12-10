// Resize PDF Pages to Specific Size
//
// Demonstrates how to load a PDF, resize the contents of all pages to a 400 × 600 point area using
// PdfFileEditor, and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output3.pdf";
        const double width = 400; // target width in points
        const double height = 600; // target height in points

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable; instantiate directly
            var editor = new PdfFileEditor();

            // Resize the contents of all pages to the specified dimensions.
            // Use the overload that accepts (string inputFile, string outputFile, int[] pageNumbers, double width, double height).
            // Pass null for pageNumbers to affect all pages.
            editor.ResizeContents(inputPath, outputPath, null, width, height);

            Console.WriteLine($"Resized PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
