// Add An Empty Page At The End Copy Its Cropbox From Page 38 Then Delete Source Page 38 And Save
// Both Pdfs
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath          = "input.pdf";
        const string outputWithEmptyPath = "output_with_empty.pdf";
        const string finalOutputPath    = "final_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF
        using (Document doc = new Document(inputPath))
        {
            // Ensure the source document has at least 38 pages
            if (doc.Pages.Count < 38)
            {
                Console.Error.WriteLine("Document does not contain page 38.");
                return;
            }

            // Add a new empty page at the end of the document
            doc.Pages.Add();
            // The newly added page is the last one
            Page newPage = doc.Pages[doc.Pages.Count];

            // Copy the CropBox from page 38 to the new empty page
            Page sourcePage = doc.Pages[38]; // 1‑based indexing
            Aspose.Pdf.Rectangle srcCrop = sourcePage.CropBox;
            newPage.CropBox = new Aspose.Pdf.Rectangle(srcCrop.LLX, srcCrop.LLY, srcCrop.URX, srcCrop.URY);

            // Save the PDF after adding the empty page (before deletion)
            doc.Save(outputWithEmptyPath);

            // Delete the original page 38
            doc.Pages.Delete(38);

            // Save the final PDF after removal
            doc.Save(finalOutputPath);
        }

        Console.WriteLine($"Saved intermediate PDF: {outputWithEmptyPath}");
        Console.WriteLine($"Saved final PDF: {finalOutputPath}");
    }
}