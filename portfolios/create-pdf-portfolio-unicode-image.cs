// Create PDF Portfolio with Unicode Image
//
// Shows how to create a PDF portfolio, embed an image file whose name contains non‑ASCII
// characters, and save the PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Path to the image file whose name contains non‑ASCII characters
        string imagePath = "画像_测试.png"; // Unicode filename
        string outputPdf = "portfolio.pdf";

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Create a new PDF document (portfolio)
        using (Document doc = new Document())
        {
            // Optional: add a blank page so the PDF has at least one page
            doc.Pages.Add();

            // Initialise the collection that holds embedded files (portfolio)
            if (doc.Collection == null)
                doc.Collection = new Collection();

            // Create a FileSpecification for the image. The file name (including Unicode characters)
            // is preserved, and the file contents are supplied via a MemoryStream.
            var fileSpec = new FileSpecification(imagePath, "Sample image with Unicode name")
            {
                Contents = new MemoryStream(File.ReadAllBytes(imagePath))
            };

            // Add the file specification to the portfolio collection
            doc.Collection.Add(fileSpec);

            // Save the PDF portfolio
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF portfolio saved to '{outputPdf}'.");
    }
}
