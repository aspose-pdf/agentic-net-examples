// Create Booklet Layout for Double‑Sided Printing
//
// Shows how to generate a booklet PDF suitable for double‑sided printing using
// Aspose.Pdf.Facades.PdfFileEditor.MakeBooklet.
//
// Aspose.PDF for .NET 26.12.0 example (Facades layouts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "booklet_output.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable – do NOT wrap it in a using block
        var editor = new PdfFileEditor();

        try
        {
            // Use the overload that only requires source and destination paths.
            // It creates a booklet layout suitable for double‑sided printing with default settings.
            bool success = editor.MakeBooklet(inputPath, outputPath);

            if (success)
                Console.WriteLine($"Booklet created successfully: {outputPath}");
            else
                Console.Error.WriteLine("Booklet creation failed.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during booklet creation: {ex.Message}");
        }
        // No Dispose call – PdfFileEditor is not IDisposable.
    }
}
