// Concatenate Multiple PDFs into a Single Document
//
// Demonstrates how to merge several PDF files into one using
// Aspose.Pdf.Facades.PdfFileEditor.Concatenate and save the result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths of PDFs to concatenate
        string[] inputFiles = { "first.pdf", "second.pdf", "third.pdf" };
        string outputFile = "merged.pdf";

        // Ensure all source files exist before proceeding
        foreach (var file in inputFiles)
        {
            if (!File.Exists(file))
            {
                Console.Error.WriteLine($"Input file not found: {file}");
                return;
            }
        }

        // PdfFileEditor does not implement IDisposable; instantiate directly
        PdfFileEditor editor = new PdfFileEditor();
        try
        {
            // Concatenate the PDFs into the specified output file
            editor.Concatenate(inputFiles, outputFile);
            Console.WriteLine($"PDFs concatenated successfully to '{outputFile}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during concatenation: {ex.Message}");
        }
    }
}