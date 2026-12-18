// Add Magenta Underline Annotation to a Specific Word
//
// The example loads a PDF, searches for the word "Confidential", and adds a magenta underline
// annotation authored by Bob over the first occurrence, then saves the result.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "UnderlinedConfidential.pdf";
        const string searchWord = "Confidential";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Search for the word "Confidential" and obtain its position
            TextFragmentAbsorber absorber = new TextFragmentAbsorber(searchWord);
            doc.Pages.Accept(absorber);

            // If the word is not found, exit
            if (absorber.TextFragments.Count == 0)
            {
                Console.WriteLine($"Word \"{searchWord}\" not found in the document.");
                return;
            }

            // Take the first occurrence (TextFragment collection is 1‑based)
            TextFragment fragment = absorber.TextFragments[1];
            int pageNumber = fragment.Page.Number; // Fixed: use fragment.Page.Number instead of non‑existent PageNumber
            Aspose.Pdf.Rectangle rect = fragment.Rectangle;

            // Create an underline annotation over the found rectangle
            UnderlineAnnotation underline = new UnderlineAnnotation(doc.Pages[pageNumber], rect)
            {
                // Set the annotation author (Title property is used for author in many annotation types)
                Title = "Bob",
                // Set the annotation color to magenta (RGB 255,0,255)
                Color = Aspose.Pdf.Color.FromRgb(255, 0, 255)
            };

            // Add the annotation to the page
            doc.Pages[pageNumber].Annotations.Add(underline);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved underlined PDF to '{outputPath}'.");
    }
}
