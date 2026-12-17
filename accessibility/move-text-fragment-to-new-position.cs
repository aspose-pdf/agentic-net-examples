// Move Text Fragment to New Position in PDF
//
// Demonstrates loading a PDF, locating a specific text fragment with TextFragmentAbsorber, changing
// its Position coordinates, and saving the modified document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string searchText = "MoveMe"; // text to relocate
        double newX = 100; // new horizontal coordinate
        double newY = 500; // new vertical coordinate

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Locate the text fragment containing the target string
                TextFragmentAbsorber absorber = new TextFragmentAbsorber(searchText);
                doc.Pages.Accept(absorber);
                TextFragmentCollection fragments = absorber.TextFragments;

                if (fragments.Count == 0)
                {
                    Console.WriteLine($"Text \"{searchText}\" not found.");
                }
                else
                {
                    // Move the first found fragment to the new position
                    TextFragment fragment = fragments[1]; // collections are 1‑based
                    fragment.Position = new Position(newX, newY);
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}