// Convert EPUB to PDF using Aspose.Pdf
//
// Shows how to load an EPUB file with EpubLoadOptions and save it as a PDF using the Aspose.Pdf
// Document class.
//
// Aspose.PDF for .NET 26.11.0 example (Conversion), compile-tested before publishing.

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
            Console.Error.WriteLine($"File not found: {epubPath}");
            return;
        }

        // Load the EPUB file with explicit load options
        EpubLoadOptions loadOptions = new EpubLoadOptions();

        // Ensure deterministic disposal of the Document
        using (Document doc = new Document(epubPath, loadOptions))
        {
            // Save the loaded document as PDF (default format)
            doc.Save(pdfPath);
        }

        Console.WriteLine($"EPUB successfully converted to PDF: '{pdfPath}'");
    }
}