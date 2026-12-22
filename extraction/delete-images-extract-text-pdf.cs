// Delete Specific Images from a PDF Page and Extract Text
//
// The example loads a PDF, removes images at indexes 2 and 4 from page 7, extracts all document
// text, and saves it to a .txt file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "extracted.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure page 7 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 7)
            {
                Console.Error.WriteLine("The document has fewer than 7 pages.");
                return;
            }

            Page page = doc.Pages[7];
            XImageCollection images = page.Resources.Images;

            // Delete images at indexes 4 and 2 (remove higher index first to keep positions correct)
            // XImageCollection is 1‑based; use Delete(index) instead of RemoveAt
            if (images.Count >= 4)
                images.Delete(4);
            else
                Console.WriteLine("Image index 4 does not exist on page 7.");

            if (images.Count >= 2)
                images.Delete(2);
            else
                Console.WriteLine("Image index 2 does not exist on page 7.");

            // Extract all text from the document
            TextAbsorber absorber = new TextAbsorber();
            doc.Pages.Accept(absorber);
            string extractedText = absorber.Text ?? string.Empty;

            // Save the extracted text to a .txt file
            File.WriteAllText(outputTxtPath, extractedText);
            Console.WriteLine($"Text extracted and saved to '{outputTxtPath}'.");
        }
    }
}
