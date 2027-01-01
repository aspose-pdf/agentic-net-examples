// Concatenate Multiple PDFs into a Single Document
//
// Demonstrates how to merge five PDF files into one PDF using Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF files to concatenate
        string[] inputFiles = new string[]
        {
            "file1.pdf",
            "file2.pdf",
            "file3.pdf",
            "file4.pdf",
            "file5.pdf"
        };

        // Verify that all input files exist
        foreach (string path in inputFiles)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"Input file not found: {path}");
                return;
            }
        }

        // Output file path
        const string outputPath = "merged.pdf";

        // PdfFileEditor does NOT implement IDisposable, so no using block
        PdfFileEditor editor = new PdfFileEditor();

        try
        {
            // Concatenate the PDFs into a single document
            editor.Concatenate(inputFiles, outputPath);
            Console.WriteLine($"Successfully concatenated PDFs to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during concatenation: {ex.Message}");
        }
    }
}