// Add StrikeOut Annotations to Confidential Words in PDF
//
// Shows how to use TextFragmentAbsorber to find each occurrence of a specific word and apply a
// StrikeOutAnnotation to it, then save the modified PDF.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string searchWord = "confidential";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Extract text fragments to obtain position information
            TextFragmentAbsorber fragmentAbsorber = new TextFragmentAbsorber();
            doc.Pages.Accept(fragmentAbsorber);

            // Iterate over all fragments and add a strike‑out annotation
            // for each occurrence of the target word (case‑insensitive)
            foreach (TextFragment fragment in fragmentAbsorber.TextFragments)
            {
                if (string.Equals(fragment.Text, searchWord, StringComparison.OrdinalIgnoreCase))
                {
                    // The fragment provides its bounding rectangle
                    // Use fully qualified type to avoid ambiguity with System.Drawing.Rectangle
                    Aspose.Pdf.Rectangle rect = fragment.Rectangle;

                    // Create the strike‑out annotation on the page where the fragment resides
                    StrikeOutAnnotation strike = new StrikeOutAnnotation(fragment.Page, rect);
                    fragment.Page.Annotations.Add(strike);
                }
            }

            // Save the modified PDF (no special SaveOptions needed for PDF output)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}