// Concatenate Multiple PDFs into a Single Document
//
// Demonstrates how to merge several PDF files into one combined PDF using Aspose.Pdf's
// PdfFileEditor.Concatenate method.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF files to concatenate
        string[] inputFiles = { "first.pdf", "second.pdf", "third.pdf" };
        const string outputFile = "combined.pdf";

        // Ensure all source files exist before proceeding
        foreach (string file in inputFiles)
        {
            if (!File.Exists(file))
            {
                Console.Error.WriteLine($"Input file not found: {file}");
                return;
            }
        }

        try
        {
            // PdfFileEditor does not implement IDisposable; instantiate directly
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the PDFs into a single output file
            editor.Concatenate(inputFiles, outputFile);

            Console.WriteLine($"PDF files concatenated successfully to '{outputFile}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during concatenation: {ex.Message}");
        }
    }
}