// Replace Placeholder Text with Auto‑Fit Font in PDF
//
// Loads a PDF, finds all occurrences of the word "Placeholder", replaces them with a new string
// while preserving the original rectangle and automatically reducing the font size to fit, then
// saves the modified PDF.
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
        const string replacementText = "Replaced Text";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Iterate through all pages and replace every occurrence of "Placeholder"
                for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
                {
                    // Absorb all text fragments that match the placeholder string
                    TextFragmentAbsorber absorber = new TextFragmentAbsorber("Placeholder");
                    doc.Pages[pageNum].Accept(absorber);

                    foreach (TextFragment fragment in absorber.TextFragments)
                    {
                        // Replace the text while keeping the original rectangle
                        fragment.Text = replacementText;
                        fragment.TextState.Font = FontRepository.FindFont("Arial");
                        // FontSize = 0 tells Aspose.Pdf to auto‑reduce the size to fit the original rectangle
                        fragment.TextState.FontSize = 0;
                        fragment.TextState.ForegroundColor = Color.Black;
                    }
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
