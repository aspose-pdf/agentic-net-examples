// Center Text Inside a FloatingBox in a PDF
//
// Demonstrates loading a PDF, creating a FloatingBox that spans the page, adding a centered
// TextFragment, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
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
            // Work with the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Create a FloatingBox that covers the whole page (float parameters required)
            FloatingBox floatingBox = new FloatingBox((float)page.PageInfo.Width, (float)page.PageInfo.Height);

            // Align the FloatingBox centrally on the page
            floatingBox.HorizontalAlignment = HorizontalAlignment.Center;
            floatingBox.VerticalAlignment   = VerticalAlignment.Center;

            // Create a TextFragment and configure its appearance
            TextFragment tf = new TextFragment("Centered text inside FloatingBox");
            tf.TextState.FontSize = 14;
            tf.TextState.Font = FontRepository.FindFont("Arial");
            tf.TextState.ForegroundColor = Color.Black;
            tf.TextState.HorizontalAlignment = HorizontalAlignment.Center;
            // VerticalAlignment is not supported on TextFragmentState; the FloatingBox handles vertical centering.

            // Add the TextFragment to the FloatingBox
            floatingBox.Paragraphs.Add(tf);

            // Add the FloatingBox to the page's content
            page.Paragraphs.Add(floatingBox);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}
