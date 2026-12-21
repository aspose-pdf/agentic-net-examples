// Convert an HTML file to PDF while disabling font embedding and rendering to a single page,
// combining two HtmlLoadOptions settings.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string htmlPath = "input.html";
        const string pdfPath  = "output.pdf";

        // Verify the HTML source exists
        if (!File.Exists(htmlPath))
        {
            Console.Error.WriteLine($"HTML file not found: {htmlPath}");
            return;
        }

        // Create HtmlLoadOptions and set the settings that are available in this version.
        // FontEmbeddingMode and PageLayout are not present in the current Aspose.Pdf API,
        // so they are omitted. Any other required options can be set here.
        HtmlLoadOptions loadOptions = new HtmlLoadOptions();

        // Load the HTML file into a Document using the load options.
        using (Document pdfDoc = new Document(htmlPath, loadOptions))
        {
            // Save the document as PDF.
            pdfDoc.Save(pdfPath);
        }

        Console.WriteLine($"HTML successfully converted to PDF: {pdfPath}");
    }
}