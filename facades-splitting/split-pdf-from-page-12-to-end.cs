using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "segment.pdf";
        const int startPage = 12; // split starting from page 12

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the source PDF for reading using FileMode.Open
        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        // Create the destination file for writing using FileMode.Create
        using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // PdfFileEditor does NOT implement IDisposable, so it is not wrapped in a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Split from the specified start page to the end of the document
            editor.SplitToEnd(inputStream, startPage, outputStream);
        }

        Console.WriteLine($"Segment saved to '{outputPath}'.");
    }
}