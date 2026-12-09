using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "rotated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Search for text fragments that contain the string "PageNumber"
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("PageNumber");
            // Apply the absorber to all pages (pages are 1‑based)
            doc.Pages.Accept(absorber);

            // Rotate each found fragment by 60 degrees
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // Rotation is specified in degrees
                fragment.TextState.Rotation = 60;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}