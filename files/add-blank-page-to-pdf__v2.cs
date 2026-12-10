// Add Blank Page to PDF and Save
//
// Demonstrates loading an existing PDF with Aspose.Pdf, inserting an empty page, and saving the
// modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths for input and output PDF files
        const string inputPath  = "input.pdf";
        const string outputPath = "output_with_blank_page.pdf";

        // Verify that the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        // Load the existing PDF, add an empty page, and save the result
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document
            doc.Pages.Add();

            // Save the modified document as a PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with an added blank page: {outputPath}");
    }
}