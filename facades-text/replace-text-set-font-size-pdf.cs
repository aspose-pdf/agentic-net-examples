// Replace Text and Set Font Size in PDF
//
// Shows how to load a PDF, locate every occurrence of "Confidential", replace it with "Public",
// change the font size to 12 points, and save the modified document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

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

        try
        {
            // Load the PDF document.
            Document pdf = new Document(inputPath);

            // Search for every occurrence of the word "Confidential".
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("Confidential");
            pdf.Pages.Accept(absorber);

            // Replace each found fragment with "Public" and set the font size to 12 points.
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.Text = "Public";
                fragment.TextState.FontSize = 12; // twelve points
                // Optional: you can also set Font, FontColor, etc., here.
            }

            // Save the modified PDF.
            pdf.Save(outputPath);

            Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
