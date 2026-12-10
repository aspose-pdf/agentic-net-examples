// Add Blank Pages and Update Layout in PDF
//
// Shows how to append blank pages to an existing PDF, reprocess paragraphs to refresh the layout,
// and save the modified document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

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

        // Open the existing PDF document
        using (Document doc = new Document(inputPath))
        {
            // Add three new blank pages at the end of the document
            for (int i = 0; i < 3; i++)
            {
                // Page.Add() creates a new page and appends it to the Pages collection
                Page newPage = doc.Pages.Add();
                // Additional page configuration (size, margins, etc.) can be set here if needed
            }

            // Reprocess paragraphs to update layout after adding pages
            doc.ProcessParagraphs();

            // Save the modified PDF with the updated page count
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated page count to '{outputPath}'.");
    }
}