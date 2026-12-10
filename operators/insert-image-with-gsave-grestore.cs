// Insert Image Using GSave and GRestore Operators
//
// Demonstrates how to wrap page content with GSave/GRestore operators, add an image to the page
// resources, draw it using a Do operator, and save the modified PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Operators), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators; // GSave, GRestore, Do

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string imagePath = "image.png";
        const string outputPdf = "output.pdf";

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
            // Work with the first page (pages are 1‑based)
            Page page = doc.Pages[1];

            // Insert GSave operator at the beginning of the content stream (1‑based index)
            page.Contents.Insert(1, new GSave());

            // Add the image to the page resources and obtain its resource name
            string imageResourceName;
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                // The Add method returns the name assigned to the image (e.g., "Im1")
                imageResourceName = page.Resources.Images.Add(imgStream);
            }

            // Insert a Do operator to draw the image right after the GSave
            page.Contents.Insert(2, new Do(imageResourceName));

            // Insert GRestore operator at the end of the content stream
            page.Contents.Add(new GRestore());

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Document saved to '{outputPdf}'.");
    }
}
