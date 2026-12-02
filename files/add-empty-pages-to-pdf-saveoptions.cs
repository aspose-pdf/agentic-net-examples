using System;
using System.IO;
using Aspose.Pdf;               // All SaveOptions subclasses are in this namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_with_extra_pages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add two empty pages at the end of the document
            doc.Pages.Add();   // first empty page
            doc.Pages.Add();   // second empty page

            // Create a PDF-specific SaveOptions instance (required when using the overload)
            PdfSaveOptions saveOptions = new PdfSaveOptions();

            // Save the modified document using the overload that accepts SaveOptions
            doc.Save(outputPath, saveOptions);
        }

        Console.WriteLine($"Document saved with two extra pages to '{outputPath}'.");
    }
}