// Remove Typewriter Form Text from PDF Page Using TextFragmentAbsorber
//
// The example loads a PDF, captures all text fragments on the second page with
// TextFragmentAbsorber, clears their text to erase typewriter form entries, and saves the modified
// document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing; page 2 is accessed with index 2
            Page pageTwo = doc.Pages[2];

            // Use TextFragmentAbsorber to collect all text fragments on page 2
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            pageTwo.Accept(absorber);

            // Remove the text of each fragment (clears typewriter form content)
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