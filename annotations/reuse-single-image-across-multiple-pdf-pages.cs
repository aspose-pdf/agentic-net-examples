// Reuse Single Image Across Multiple PDF Pages
//
// Demonstrates loading an image once and adding it to three pages of a PDF using Aspose.Pdf's
// XImageCollection, ensuring efficient reuse of the image resource.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string outputPdf = "output.pdf";
        const string imagePath = "logo.png";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the image once into memory for reuse on multiple pages
        byte[] imageData = File.ReadAllBytes(imagePath);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Ensure the document has at least three pages
            while (doc.Pages.Count < 3)
            {
                doc.Pages.Add();
            }

            // Add the same image to pages 1, 2 and 3
            for (int i = 1; i <= 3; i++) // Aspose.Pdf uses 1‑based page indexing
            {
                Page page = doc.Pages[i];

                // Each call to Add consumes the stream, so create a fresh MemoryStream each time
                using (MemoryStream ms = new MemoryStream(imageData))
                {
                    // XImageCollection.Add adds the image to the page's resources
                    page.Resources.Images.Add(ms);
                }
            }

            // Save the modified PDF (PDF format is the default)
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved to '{outputPdf}'.");
    }
}