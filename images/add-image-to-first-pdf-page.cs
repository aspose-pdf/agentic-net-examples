// Add Image to First PDF Page
//
// Loads a PDF, inserts an image onto page 1 at a specified rectangle, and saves the modified
// document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string imagePath = "image.jpg";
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            Page page = doc.Pages[1];

            // Add the image to the page resources and obtain its resource name
            string imgName;
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                imgName = page.Resources.Images.Add(imgStream);
            }

            // Define the position and size of the image using a fully qualified Rectangle
            // (llx, lly) = lower‑left corner, (urx, ury) = upper‑right corner
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 700);

            // Add the image to the page at the specified rectangle using the resource name
            page.AddImage(imgName, rect);

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Image added and PDF saved to '{outputPdfPath}'.");
    }
}
