// Insert Image into PDF Page Using AddImage
//
// Demonstrates loading a PDF with Aspose.Pdf, defining a placement rectangle, adding an image to a
// specific page via Page.AddImage, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath    = "input.pdf";
        const string imagePath  = "logo.png";
        const string outputPath = "output.pdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image not found: {imagePath}");
            return;
        }

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Pages are 1‑based; get the first page
            Page page = doc.Pages[1];

            // Define the placement rectangle (lower‑left x/y, upper‑right x/y) in points
            // Example rectangle: 100 pt wide, 100 pt high, positioned at (50, 500)
            Rectangle rect = new Rectangle(50, 500, 150, 600);

            // Insert the image onto the page at the specified rectangle using the string overload
            page.AddImage(imagePath, rect);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Image inserted and saved to '{outputPath}'.");
    }
}
