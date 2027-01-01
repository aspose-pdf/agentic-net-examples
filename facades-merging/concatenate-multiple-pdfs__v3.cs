// Concatenate Multiple PDFs into a Single Document
//
// Demonstrates how to merge three separate PDF files into one combined PDF using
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
        // Input PDF files to be concatenated
        string[] inputFiles = { "first.pdf", "second.pdf", "third.pdf" };
        // Output combined PDF file
        string outputFile = "combined.pdf";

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
            // PdfFileEditor does NOT implement IDisposable; instantiate directly
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the PDFs into the specified output file
            editor.Concatenate(inputFiles, outputFile);

            Console.WriteLine($"Successfully created '{outputFile}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during concatenation: {ex.Message}");
        }
    }
}