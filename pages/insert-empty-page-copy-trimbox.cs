// Insert Empty Page and Copy TrimBox from Another Page
//
// Demonstrates how to add a new blank page to a PDF, copy the TrimBox dimensions from an existing
// page (page 6), and save the modified document using Aspose.Pdf.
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
            // Verify that page 6 exists
            if (doc.Pages.Count < 6)
            {
                Console.Error.WriteLine("The document contains fewer than 6 pages.");
                return;
            }

            // Retrieve the TrimBox from page 6
            Page sourcePage = doc.Pages[6];
            Aspose.Pdf.Rectangle srcTrim = sourcePage.TrimBox;

            // Insert a new empty page (added at the end of the document)
            Page newPage = doc.Pages.Add();

            // Assign the TrimBox of the new page to match page 6
            newPage.TrimBox = new Aspose.Pdf.Rectangle(srcTrim.LLX, srcTrim.LLY, srcTrim.URX, srcTrim.URY);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}