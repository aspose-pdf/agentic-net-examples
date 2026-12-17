// Vertically Align Multiple Text Fragments in PDF
//
// Loads a PDF, adds several text fragments positioned at the same X coordinate with consistent
// vertical spacing, and saves the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "aligned_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Choose the page where the text will be adjusted (first page in this example)
            Page page = doc.Pages[1];

            // Define the vertical alignment parameters
            double targetX = 100;   // X coordinate (points) where all texts will be aligned
            double startY = 700;    // Starting Y coordinate (points) for the first text
            double lineSpacing = 20; // Space between consecutive lines

            // Example texts to be placed; in a real scenario these could be extracted or predefined
            string[] textsToAlign = new string[]
            {
                "First aligned line",
                "Second aligned line",
                "Third aligned line",
                "Fourth aligned line"
            };

            // Add each text fragment at the calculated vertical position
            for (int i = 0; i < textsToAlign.Length; i++)
            {
                TextFragment fragment = new TextFragment(textsToAlign[i]);

                // Set the position so that all fragments share the same X coordinate
                // and are spaced vertically according to lineSpacing
                fragment.Position = new Position(targetX, startY - i * lineSpacing);

                // Optional: set text color and font for better visibility
                fragment.TextState.ForegroundColor = Aspose.Pdf.Color.Black;
                fragment.TextState.FontSize = 12;

                // Add the fragment to the page's paragraph collection
                page.Paragraphs.Add(fragment);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with vertically aligned text to '{outputPath}'.");
    }
}