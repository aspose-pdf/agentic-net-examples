// Replace Text with Bold Red Styling in PDF
//
// Demonstrates loading a PDF, finding the text "Version A", replacing it with "Version B", applying
// bold font style and red color, and saving the result using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // FontStyles, TextFragmentAbsorber, TextFragment

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document pdf = new Document(inputPath);

        // Search for the text "Version A"
        TextFragmentAbsorber absorber = new TextFragmentAbsorber("Version A");
        pdf.Pages.Accept(absorber);

        // Replace each occurrence with "Version B" and apply bold + red style
        foreach (TextFragment fragment in absorber.TextFragments)
        {
            fragment.Text = "Version B";
            fragment.TextState.FontStyle = FontStyles.Bold;
            fragment.TextState.ForegroundColor = Aspose.Pdf.Color.Red;
        }

        // Save the modified PDF
        pdf.Save(outputPath);

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
