// Merge Multiple PDFs into a Single Document
//
// Shows how to collect all PDF files from a folder, concatenate them using
// Aspose.Pdf.Facades.PdfFileEditor, and write the combined PDF to disk.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Folder containing the PDF files to merge
        const string sourceFolder = @"C:\PdfFolder";
        // Path for the combined output PDF
        const string outputPath = @"C:\PdfFolder\Combined.pdf";

        if (!Directory.Exists(sourceFolder))
        {
            Console.Error.WriteLine($"Source folder not found: {sourceFolder}");
            return;
        }

        // Retrieve all PDF files in the folder (alphabetical order)
        string[] pdfFiles = Directory.GetFiles(sourceFolder, "*.pdf");
        if (pdfFiles.Length == 0)
        {
            Console.Error.WriteLine("No PDF files found to concatenate.");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable – do NOT use a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the PDFs into a single document
            // The overload accepts an array of input file paths and the output file path
            editor.Concatenate(pdfFiles, outputPath);

            Console.WriteLine($"Successfully concatenated {pdfFiles.Length} PDFs to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during concatenation: {ex.Message}");
        }
    }
}