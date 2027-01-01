// Concatenate Two PDFs into a Single Document
//
// Demonstrates how to merge two existing PDF files into one using Aspose.Pdf.Facades.PdfFileEditor
// and write the result to a specified output directory.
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
        const string firstPdf = "first.pdf";
        const string secondPdf = "second.pdf";

        // Target directory and output file
        const string outputDir = "Output";
        string outputPdf = Path.Combine(outputDir, "merged.pdf");

        // Verify that both source PDFs exist
        if (!File.Exists(firstPdf) || !File.Exists(secondPdf))
        {
            Console.Error.WriteLine("Error: One or both source PDF files were not found.");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // PdfFileEditor does NOT implement IDisposable; instantiate directly
        PdfFileEditor editor = new PdfFileEditor();

        // Concatenate the two PDFs and write the result to the target path
        editor.Concatenate(firstPdf, secondPdf, outputPdf);

        Console.WriteLine($"Successfully concatenated PDFs to: {outputPdf}");
    }
}