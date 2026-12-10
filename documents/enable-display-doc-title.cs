// Enable DisplayDocTitle and Save PDF
//
// Loads a PDF with Aspose.Pdf, sets the DisplayDocTitle flag so PDF viewers show the document
// title, and saves the updated file as TitleDisplayed.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "TitleDisplayed.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Enable the DisplayDocTitle flag so PDF viewers show the document title
            doc.DisplayDocTitle = true;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved with DisplayDocTitle enabled to '{outputPath}'.");
    }
}