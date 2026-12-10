// Concatenate Multiple PDFs into a Single Document
//
// Shows how to collect PDF files from a folder, sort them, and merge them into one PDF using
// Aspose.Pdf's PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Folder containing PDF files to concatenate
        const string sourceFolder = @"C:\PdfFolder";
        // Path for the combined output PDF
        const string outputPath = @"C:\PdfFolder\Combined.pdf";

        // Verify the source folder exists
        if (!Directory.Exists(sourceFolder))
        {
            Console.Error.WriteLine($"Source folder not found: {sourceFolder}");
            return;
        }

        // Retrieve all PDF files (non‑recursive) and sort them alphabetically
        string[] pdfFiles = Directory.GetFiles(sourceFolder, "*.pdf");
        if (pdfFiles.Length == 0)
        {
            Console.Error.WriteLine("No PDF files found to concatenate.");
            return;
        }
        Array.Sort(pdfFiles, StringComparer.InvariantCultureIgnoreCase);

        // PdfFileEditor does NOT implement IDisposable – do NOT wrap in using
        PdfFileEditor editor = new PdfFileEditor();

        try
        {
            // Concatenate the PDFs into a single document
            editor.Concatenate(pdfFiles, outputPath);
            Console.WriteLine($"Successfully concatenated {pdfFiles.Length} PDFs to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during concatenation: {ex.Message}");
        }
    }
}