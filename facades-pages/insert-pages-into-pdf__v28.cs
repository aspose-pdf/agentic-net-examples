// Insert Pages from One PDF into Another
//
// Shows how to insert pages 3‑8 from a source PDF into a target PDF at page 104 using
// Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input and output file paths
        const string targetPath = "target.pdf";   // Document into which pages will be inserted
        const string sourcePath = "source.pdf";   // Document providing pages 3‑8
        const string outputPath = "merged.pdf";   // Resulting document

        // Insertion parameters
        const int insertAtPage = 104;   // Insert after page 103 (position is 1‑based)
        const int startPage = 3;        // First page to take from source.pdf
        const int endPage   = 8;        // Last page to take from source.pdf

        // Verify that source files exist
        if (!File.Exists(targetPath))
        {
            Console.Error.WriteLine($"Target file not found: {targetPath}");
            return;
        }
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable, so no using block is needed
            PdfFileEditor editor = new PdfFileEditor();

            // Insert pages 3‑8 from source.pdf into target.pdf at position 104,
            // and save the result as merged.pdf
            editor.Insert(
                inputFile:      targetPath,
                insertLocation: insertAtPage,
                portFile:       sourcePath,
                startPage:      startPage,
                endPage:        endPage,
                outputFile:     outputPath
            );

            Console.WriteLine($"Successfully created '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}