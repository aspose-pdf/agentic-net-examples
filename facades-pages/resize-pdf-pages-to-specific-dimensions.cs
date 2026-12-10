// Resize PDF Pages to Specific Dimensions
//
// Demonstrates how to load a PDF, change each page's width and height, optionally adjust the
// MediaBox, and save the result using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output9.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Desired page size in points (1 point = 1/72 inch)
        double width = 400;   // points
        double height = 600;  // points
        bool changeMediaBox = true; // keep semantics – we will also adjust the MediaBox

        // Load the PDF with the core Document class (PdfFileEditor does not expose ChangePageSize)
        Document doc = new Document(inputPath);

        // Resize every page
        foreach (Page page in doc.Pages)
        {
            // Set the page dimensions
            page.PageInfo.Width = width;
            page.PageInfo.Height = height;

            // Optionally adjust the MediaBox to match the new size
            if (changeMediaBox)
            {
                page.MediaBox = new Rectangle(0, 0, width, height);
            }
        }

        // Save the resized PDF
        doc.Save(outputPath);
    }
}
