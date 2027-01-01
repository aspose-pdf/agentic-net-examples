// Create Booklet PDF Using Streams and A5 Page Size
//
// Demonstrates how to use Aspose.Pdf's PdfFileEditor to generate a booklet from an existing PDF by
// reading and writing through FileStream objects and specifying the A5 page size.
//
// Aspose.PDF for .NET 26.12.0 example (Facades layouts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "booklet_stream_A5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open input and output streams; ensure they are disposed properly
        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // PdfFileEditor does not implement IDisposable, so it is not wrapped in a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Create a booklet with A5 page size
            editor.MakeBooklet(inputStream, outputStream, PageSize.A5);
        }

        Console.WriteLine($"Booklet created: {outputPath}");
    }
}