// Append Empty Page and Copy TrimBox from Page 13
//
// Shows how to add a blank page to a PDF, assign its TrimBox from an existing page (page 13), and
// save the modified document.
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

        using (Document doc = new Document(inputPath))
        {
            // Verify that page 13 exists (pages are 1‑based)
            if (doc.Pages.Count < 13)
            {
                Console.Error.WriteLine("The document contains fewer than 13 pages.");
                return;
            }

            // Append an empty page at the end of the document
            Page newPage = doc.Pages.Add();

            // Copy the TrimBox from page 13 to the new page
            Aspose.Pdf.Rectangle sourceTrimBox = doc.Pages[13].TrimBox;
            newPage.TrimBox = sourceTrimBox;

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}