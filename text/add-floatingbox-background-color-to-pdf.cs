// Add FloatingBox with Background Color to PDF
//
// Loads an existing PDF, creates a FloatingBox with a light gray background and black border, adds
// it to the first page, and saves the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure there is at least one page to work with
            if (doc.Pages.Count == 0)
            {
                Console.Error.WriteLine("The document has no pages.");
                return;
            }

            // Get the first page
            Page page = doc.Pages[1];

            // Create a FloatingBox (width, height). Position is controlled by the page layout –
            // for a simple example we add it as the first paragraph on the page.
            float boxWidth = 200f;   // width in points
            float boxHeight = 50f;   // height in points
            FloatingBox floatingBox = new FloatingBox(boxWidth, boxHeight);

            // Set visual appearance
            floatingBox.BackgroundColor = Color.LightGray; // background fill
            floatingBox.Border = new BorderInfo(BorderSide.All, 1f, Color.Black); // thin black border

            // Add the FloatingBox to the page content
            page.Paragraphs.Add(floatingBox);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with FloatingBox background color to '{outputPath}'.");
    }
}
