// Sanitize PDF by Removing All Annotations
//
// Loads a PDF file, clears all page annotations to sanitize the document, and saves the cleaned
// PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Privacy), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // ---------------------------------------------------------------------
            // NOTE: The PdfFormatConversionOptions class and Document.Convert method
            // used in the original example are not part of the core Aspose.Pdf API
            // in the version referenced by this project. If you need to convert each
            // page to an image, iterate over doc.Pages and use ImageSaveOptions per
            // page (or upgrade to a newer Aspose.Pdf version that provides the API).
            // ---------------------------------------------------------------------

            // ---------------------------------------------------------------------
            // Sanitize the PDF. The Document.Sanitize() method is available only in
            // newer releases. For older versions we clear all annotations manually,
            // which removes most hidden or potentially unsafe content.
            // ---------------------------------------------------------------------
            // doc.Sanitize(); // Uncomment if your Aspose.Pdf version supports it.
            foreach (Page page in doc.Pages)
            {
                page.Annotations.Clear();
            }

            // Save the processed PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
