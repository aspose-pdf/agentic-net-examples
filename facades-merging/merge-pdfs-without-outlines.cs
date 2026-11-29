using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string firstPdf  = "first.pdf";
        const string secondPdf = "second.pdf";
        const string outputPdf = "merged.pdf";

        // Ensure the source files exist
        if (!File.Exists(firstPdf))
        {
            Console.Error.WriteLine($"File not found: {firstPdf}");
            return;
        }
        if (!File.Exists(secondPdf))
        {
            Console.Error.WriteLine($"File not found: {secondPdf}");
            return;
        }

        // PdfFileEditor does not implement IDisposable, so we instantiate it directly
        PdfFileEditor editor = new PdfFileEditor();

        // Disable copying of outlines (bookmarks) from the source PDFs
        editor.CopyOutlines = false;

        // Concatenate the PDFs and save the result
        string[] sourceFiles = new[] { firstPdf, secondPdf };
        editor.Concatenate(sourceFiles, outputPdf);

        Console.WriteLine($"PDFs concatenated successfully to '{outputPdf}'.");
    }
}