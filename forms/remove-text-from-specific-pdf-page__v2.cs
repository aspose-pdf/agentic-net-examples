// Remove Text from a Specific PDF Page Using TextFragmentAbsorber
//
// Demonstrates how to load a PDF, use TextFragmentAbsorber to capture all text fragments on page
// 24, clear their content, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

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

        using (Document doc = new Document(inputPath))
        {
            if (doc.Pages.Count < 24)
            {
                Console.Error.WriteLine("Document has fewer than 24 pages.");
                return;
            }

            // Absorb all text fragments on page 24
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            doc.Pages[24].Accept(absorber);

            // Clear the text of each fragment (removes it)
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.Text = string.Empty;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}