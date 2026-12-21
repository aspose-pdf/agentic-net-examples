// Convert Markdown to PDF using Aspose.Pdf
//
// Shows how to load a Markdown file with MdLoadOptions and save it as a PDF document using
// Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string markdownPath = "input.md";
        const string pdfPath = "output.pdf";

        if (!File.Exists(markdownPath))
        {
            Console.Error.WriteLine($"File not found: {markdownPath}");
            return;
        }

        // Load the Markdown file using MdLoadOptions
        MdLoadOptions loadOptions = new MdLoadOptions();

        // Wrap the Document in a using block for proper disposal
        using (Document doc = new Document(markdownPath, loadOptions))
        {
            // Save the document as PDF (default format)
            doc.Save(pdfPath);
        }

        Console.WriteLine($"Markdown file converted and saved as PDF: {pdfPath}");
    }
}