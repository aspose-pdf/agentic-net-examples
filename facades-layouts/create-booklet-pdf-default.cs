// Create Booklet PDF with Default Settings
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to convert an existing PDF into a
// booklet using the default configuration.
//
// Aspose.PDF for .NET 26.12.0 example (Facades layouts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string outputPath = "booklet_default.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does not implement IDisposable; instantiate normally.
        PdfFileEditor editor = new PdfFileEditor();

        // Create booklet with default settings (null).
        editor.MakeBooklet(inputPath, outputPath, null);

        Console.WriteLine($"Booklet created: {outputPath}");
    }
}