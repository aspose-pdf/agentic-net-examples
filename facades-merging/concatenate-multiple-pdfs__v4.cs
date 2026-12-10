// Concatenate Multiple PDFs into a Single Document
//
// Demonstrates how to merge five PDF files into one using
// Aspose.Pdf.Facades.PdfFileEditor.Concatenate and save the result locally.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths of the PDFs to concatenate
        string[] inputFiles = new string[]
        {
            "file1.pdf",
            "file2.pdf",
            "file3.pdf",
            "file4.pdf",
            "file5.pdf"
        };

        // Verify that each input file exists
        foreach (string path in inputFiles)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"Input file not found: {path}");
                return;
            }
        }

        // Destination file for the merged PDF
        const string outputFile = "merged.pdf";

        // PdfFileEditor does NOT implement IDisposable – do NOT wrap in a using block
        PdfFileEditor editor = new PdfFileEditor();

        try
        {
            // Concatenate the PDFs into a single document
            editor.Concatenate(inputFiles, outputFile);
            Console.WriteLine($"Successfully concatenated PDFs to '{outputFile}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during concatenation: {ex.Message}");
        }
    }
}