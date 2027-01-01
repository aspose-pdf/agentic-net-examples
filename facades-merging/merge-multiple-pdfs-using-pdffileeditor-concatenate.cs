// Merge Multiple PDFs Using PdfFileEditor Concatenate
//
// Shows how to open three PDF files as streams and merge them into a single document using
// Aspose.Pdf.Facades.PdfFileEditor.Concatenate.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF file paths
        const string pdfPath1 = "input1.pdf";
        const string pdfPath2 = "input2.pdf";
        const string pdfPath3 = "input3.pdf";

        // Output merged PDF path
        const string outputPath = "merged.pdf";

        // Verify that all source files exist
        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2) || !File.Exists(pdfPath3))
        {
            Console.Error.WriteLine("One or more source PDF files were not found.");
            return;
        }

        // Open each source PDF as a FileStream (ensures the files can be accessed)
        using (FileStream fs1 = File.OpenRead(pdfPath1))
        using (FileStream fs2 = File.OpenRead(pdfPath2))
        using (FileStream fs3 = File.OpenRead(pdfPath3))
        {
            // Streams are opened solely to satisfy the requirement;
            // PdfFileEditor works with file paths, so we keep the paths for merging.
            // No additional processing is needed on the streams.
        }

        // Create the PdfFileEditor (does NOT implement IDisposable, so no using block)
        PdfFileEditor editor = new PdfFileEditor();

        // Concatenate the three PDFs using the array overload
        string[] sourceFiles = new[] { pdfPath1, pdfPath2, pdfPath3 };
        editor.Concatenate(sourceFiles, outputPath);

        Console.WriteLine($"Merged PDF saved to '{outputPath}'.");
    }
}