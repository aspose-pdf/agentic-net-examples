// Append Empty Page and Copy CropBox from Page 11
//
// Demonstrates how to add a new blank page to a PDF, copy the CropBox from an existing page (page
// 11), and save the updated document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Core Aspose.Pdf namespace
using Aspose.Pdf.Text;          // If needed for other operations (not required here)

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the source document has at least 11 pages
            if (doc.Pages.Count < 11)
            {
                Console.Error.WriteLine("Document does not contain page 11.");
                return;
            }

            // Append a new empty page at the end of the document
            Page newPage = doc.Pages.Add();

            // Retrieve the CropBox of page 11 (1‑based indexing)
            Page sourcePage = doc.Pages[11];
            Aspose.Pdf.Rectangle sourceCropBox = sourcePage.CropBox;

            // Assign the CropBox of the new page to match page 11
            newPage.CropBox = new Aspose.Pdf.Rectangle(
                sourceCropBox.LLX,
                sourceCropBox.LLY,
                sourceCropBox.URX,
                sourceCropBox.URY);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with appended page: {outputPath}");
    }
}