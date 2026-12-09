using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "rotated_signature.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Find all text fragments that contain the word "Signature"
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("Signature");
            doc.Pages.Accept(absorber);

            // Rotate each found fragment by 45 degrees
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.TextState.Rotation = 45;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Rotated PDF saved to '{outputPath}'.");
    }
}