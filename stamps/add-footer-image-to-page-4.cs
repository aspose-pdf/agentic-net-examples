// Add Footer Image to Page 4 Using FloatingBox
//
// Demonstrates loading a PDF, creating a FloatingBox with a background image, positioning it
// absolutely on page 4, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string footerImagePath = "footer_small.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(footerImagePath))
        {
            Console.Error.WriteLine($"Footer image not found: {footerImagePath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 4 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("Document contains fewer than 4 pages.");
                return;
            }

            // Access page 4
            Page page = doc.Pages[4];

            // Create a FloatingBox and configure it as an absolute positioned element
            FloatingBox footerBox = new FloatingBox
            {
                // Position relative to the page (left, top)
                PositioningMode = ParagraphPositioningMode.Absolute,
                Left = 5,
                Top = 550,
                // Set the background image. Use a FileStream because the Image ctor does not accept a path string.
                BackgroundImage = new Image
                {
                    ImageStream = new FileStream(footerImagePath, FileMode.Open, FileAccess.Read)
                }
            };

            // Add the FloatingBox to the page's paragraph collection (not to Annotations)
            page.Paragraphs.Add(footerBox);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with footer to '{outputPath}'.");
    }
}
