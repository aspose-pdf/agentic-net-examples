// Add FloatingBox with Background Color and Vertical Alignment to PDF
//
// The example loads an existing PDF, creates a FloatingBox with a light‑gray background and
// centered vertical alignment, adds text to it, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // for TextFragment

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
            // Access the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Create a FloatingBox and define its position and size
            FloatingBox floatingBox = new FloatingBox();
            // Position (left) and (top) coordinates – lower‑left origin
            floatingBox.Left = 100;   // llx
            floatingBox.Top = 500;    // lly (bottom of the box)
            // Size of the box (width = urx‑llx, height = ury‑lly)
            floatingBox.Width = 200;  // 300‑100
            floatingBox.Height = 100; // 600‑500
            // Set background color using Aspose.Pdf.Color (cross‑platform)
            floatingBox.BackgroundColor = Aspose.Pdf.Color.LightGray;
            // Set vertical alignment of the content inside the box
            floatingBox.VerticalAlignment = VerticalAlignment.Center;

            // Optional: add some text inside the floating box
            TextFragment tf = new TextFragment("Floating box content");
            floatingBox.Paragraphs.Add(tf);

            // Add the floating box to the page's paragraphs collection
            page.Paragraphs.Add(floatingBox);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with FloatingBox to '{outputPath}'.");
    }
}
