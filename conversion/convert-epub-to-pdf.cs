// Convert EPUB to PDF with Aspose.Pdf
//
// Shows how to load an EPUB file using EpubLoadOptions and save it as a PDF document with
// Aspose.Pdf in C#.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string epubPath = "input.epub";
        const string pdfPath  = "output.pdf";

        if (!File.Exists(epubPath))
        {
            Console.Error.WriteLine($"EPUB file not found: {epubPath}");
            return;
        }

        // Load the EPUB file with explicit load options
        EpubLoadOptions loadOptions = new EpubLoadOptions();

        // Wrap the Document in a using block for deterministic disposal
        using (Document doc = new Document(epubPath, loadOptions))
        {
            // Save the loaded document as PDF (default format)
            doc.Save(pdfPath);
        }

        Console.WriteLine($"EPUB successfully converted to PDF: {pdfPath}");
    }
}