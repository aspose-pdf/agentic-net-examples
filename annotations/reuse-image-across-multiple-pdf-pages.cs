// Reuse Image Across Multiple PDF Pages
//
// Shows how to load a PDF, add an image to the document resources once, and reuse that image on
// five pages before saving the file.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Ensure the document has at least five pages (Aspose.Pdf uses 1‑based indexing)
            while (doc.Pages.Count < 5)
            {
                doc.Pages.Add();
            }

            // Add the image once to the resources of the first page and keep the resource name.
            string imageResourceName;
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                // The overload that returns the resource name (string) is required for Page.AddImage(string, Rectangle).
                imageResourceName = doc.Pages[1].Resources.Images.Add(imgStream);
            }

            // Define a rectangle where the image will be placed on each page.
            // Use Aspose.Pdf.Rectangle to avoid ambiguity with System.Drawing.Rectangle.
            var imageRect = new Aspose.Pdf.Rectangle(50, 750, 150, 850);

            // Reuse the same image on the first five pages.
            for (int i = 1; i <= 5; i++)
            {
                Page page = doc.Pages[i];
                // Add the image to the current page using the shared resource name.
                page.AddImage(imageResourceName, imageRect);
            }

            // Save the modified PDF.
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved to '{outputPdf}'.");
    }
}
