// Concatenate PDFs from a Folder Using PdfFileEditor
//
// Demonstrates how to merge all PDF files in a specified directory into a single document with
// Aspose.Pdf.Facades.PdfFileEditor, disabling outline copying.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Folder containing the PDFs to merge
        const string inputFolder = "pdfs";
        // Path for the merged output PDF
        const string outputPdf = "merged.pdf";

        // Verify the input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Folder not found: {inputFolder}");
            return;
        }

        // Collect all PDF files in the folder (alphabetical order)
        string[] sourceFiles = Directory.GetFiles(inputFolder, "*.pdf");
        if (sourceFiles.Length == 0)
        {
            Console.Error.WriteLine("No PDF files found to merge.");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable, so no using block
        PdfFileEditor editor = new PdfFileEditor();

        // Do not copy outlines/bookmarks from the source PDFs into the merged document
        editor.CopyOutlines = false;

        // Concatenate the PDFs into a single file
        editor.Concatenate(sourceFiles, outputPdf);

        Console.WriteLine($"Merged PDF saved to '{outputPdf}'.");
    }
}