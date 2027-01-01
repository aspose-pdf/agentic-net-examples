// Create Booklet PDF with PdfFileEditor
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to convert an existing PDF into booklet
// format by reading from an input FileStream and writing the result to an output FileStream.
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
        const string outputPath = "booklet_stream_default.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PdfFileEditor editor = new PdfFileEditor();
            editor.MakeBooklet(inputStream, outputStream);
        }

        Console.WriteLine($"Booklet created: {outputPath}");
    }
}