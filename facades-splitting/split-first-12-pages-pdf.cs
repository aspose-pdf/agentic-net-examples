using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "first12pages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the source PDF as a read‑only stream
        using (FileStream inputStream = File.OpenRead(inputPath))
        // Create the destination PDF as a writeable stream
        using (FileStream outputStream = File.Create(outputPath))
        {
            // PdfFileEditor does NOT implement IDisposable, so it is not wrapped in a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Split the first 12 pages from the source stream and write them to the output stream
            editor.SplitFromFirst(inputStream, 12, outputStream);
        }

        Console.WriteLine($"First 12 pages saved to '{outputPath}'.");
    }
}