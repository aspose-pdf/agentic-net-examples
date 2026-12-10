// Add Replaceable Symbol Footer to PDF Pages
//
// Shows how to load a PDF with Aspose.Pdf, iterate through each page, add a TextStamp containing
// the replaceable symbol $p as a footer, and save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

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
            // Iterate over all pages (1‑based indexing is handled by the collection)
            foreach (Page page in doc.Pages)
            {
                // Create a text stamp containing the replaceable symbol $p
                TextStamp footerStamp = new TextStamp("$p");

                // Customize appearance (font, size, color)
                footerStamp.TextState.Font = FontRepository.FindFont("Arial");
                footerStamp.TextState.FontSize = 12;
                footerStamp.TextState.ForegroundColor = Color.Gray;

                // Position the stamp at the bottom centre of the page
                footerStamp.HorizontalAlignment = HorizontalAlignment.Center;
                footerStamp.VerticalAlignment = VerticalAlignment.Bottom;
                footerStamp.BottomMargin = 10; // optional margin from the bottom edge

                // Add the stamp to the page (acts as a footer)
                page.AddStamp(footerStamp);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with footers to '{outputPath}'.");
    }
}
