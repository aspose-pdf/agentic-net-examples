// Insert Page Break into PDF Using Streams
//
// Demonstrates adding a page break to a PDF by using Aspose.Pdf.Facades.PdfFileEditor with source
// and destination streams and saving the modified document.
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
        const string outputPath = "output_with_break.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open source and destination streams.
        // The source stream is opened for reading, the destination stream for writing.
        using (FileStream sourceStream = File.OpenRead(inputPath))
        using (FileStream destinationStream = File.Create(outputPath))
        {
            // Define a page break. The PageBreak struct requires a constructor with page number
            // and offset (offset is the distance from the top of the page where the break occurs).
            // An offset of 0 inserts the break exactly after the specified page.
            var pageBreak = new PdfFileEditor.PageBreak(1, 0);

            // Add the page break using the overload that accepts streams and an array of PageBreak objects.
            new PdfFileEditor().AddPageBreak(sourceStream, destinationStream, new[] { pageBreak });
        }

        Console.WriteLine($"Page break added. Output saved to '{outputPath}'.");
    }
}
