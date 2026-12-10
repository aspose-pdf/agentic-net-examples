// Add FloatingBox with Background Image to PDF Page
//
// Demonstrates loading a PDF, creating a FloatingBox with a specific size and background image,
// adding it to page 3, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing; // Image class resides here

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string outputPdf = "output.pdf";
        const string bgImage   = "side_note.png";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        if (!File.Exists(bgImage))
        {
            Console.Error.WriteLine($"Background image not found: {bgImage}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdf))
        {
            // Aspose.Pdf uses 1‑based page indexing; page 3 is accessed via index 3.
            Page page = doc.Pages[3];

            // Create a FloatingBox with the required size and background image.
            FloatingBox floatingBox = new FloatingBox
            {
                Height = 300,
                Width  = 200,
                // Use the correct property to set an image file path.
                BackgroundImage = new Image { File = bgImage }
            };

            // Add the FloatingBox to the page's paragraph collection.
            page.Paragraphs.Add(floatingBox);

            // Save the modified document.
            doc.Save(outputPdf);
        }

        Console.WriteLine($"FloatingBox added and saved to '{outputPdf}'.");
    }
}
