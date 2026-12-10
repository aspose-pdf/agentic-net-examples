// Place Image on PDF Page with Translation Matrix
//
// Demonstrates loading a PDF, adding an image as an XObject, applying a translation matrix using
// ConcatenateMatrix, and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string imagePath = "image.png";
        const string outputPdfPath = "output.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            Page page = doc.Pages[1];

            // Add the image to the page's resources and obtain its name
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                string imgName = page.Resources.Images.Add(imgStream);

                // Build the content stream that draws the image with a translation matrix
                // Save graphics state
                page.Contents.Add(new GSave());
                // Apply translation (move 100 units right, 200 units up)
                page.Contents.Add(new ConcatenateMatrix(1, 0, 0, 1, 100, 200));
                // Paint the image XObject
                page.Contents.Add(new Do(imgName));
                // Restore graphics state
                page.Contents.Add(new GRestore());
            }

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Image placed with translation matrix and saved to '{outputPdfPath}'.");
    }
}
