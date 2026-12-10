// Split PDF into Individual Pages Using PdfFileEditor
//
// Shows how to split a PDF into separate page PDFs by calling PdfFileEditor.SplitToPages and saving
// each returned MemoryStream as an individual file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputDir = "SplitPages";

        // Verify the source PDF exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDir);

        // PdfFileEditor does NOT implement IDisposable; instantiate directly.
        PdfFileEditor editor = new PdfFileEditor();

        // Split the PDF into individual pages.
        // Each page is returned as a MemoryStream.
        MemoryStream[] pageStreams = editor.SplitToPages(inputPath);

        // Save each MemoryStream as a separate PDF file.
        for (int i = 0; i < pageStreams.Length; i++)
        {
            MemoryStream ms = pageStreams[i];
            ms.Position = 0; // Reset position before reading.

            string outPath = Path.Combine(outputDir, $"Page_{i + 1}.pdf");

            // Write the stream content to a file.
            using (FileStream file = new FileStream(outPath, FileMode.Create, FileAccess.Write))
            {
                ms.CopyTo(file);
            }

            Console.WriteLine($"Saved page {i + 1} → {outPath}");
        }

        // Dispose the MemoryStreams after use.
        foreach (var ms in pageStreams)
        {
            ms.Dispose();
        }
    }
}