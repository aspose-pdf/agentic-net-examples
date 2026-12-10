// Concatenate Two PDFs with Aspose.Pdf
//
// Demonstrates how to merge two PDF files into a single document using Aspose.Pdf's PdfFileEditor
// class and its Concatenate method.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF files to be concatenated
        const string firstPdfPath  = @"C:\Docs\first.pdf";
        const string secondPdfPath = @"C:\Docs\second.pdf";

        // Output directory and file
        const string outputDir  = @"C:\Docs\Combined";
        const string outputFile = "merged.pdf";

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, outputFile);

        // Validate input files
        if (!File.Exists(firstPdfPath))
        {
            Console.Error.WriteLine($"File not found: {firstPdfPath}");
            return;
        }
        if (!File.Exists(secondPdfPath))
        {
            Console.Error.WriteLine($"File not found: {secondPdfPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable; do NOT use a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the two PDFs into the target file
            editor.Concatenate(firstPdfPath, secondPdfPath, outputPath);

            Console.WriteLine($"PDFs concatenated successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during concatenation: {ex.Message}");
        }
    }
}