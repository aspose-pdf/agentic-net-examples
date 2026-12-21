// Load a PDF, enable document.DisplayDocTitle, and save the updated document as TitleDisplayed.pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Enable the DisplayDocTitle flag so viewers show the document title
            doc.DisplayDocTitle = true;

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with DisplayDocTitle enabled to '{outputPath}'.");
    }
}