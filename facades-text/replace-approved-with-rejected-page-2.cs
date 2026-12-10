// Replace 'Approved' with 'Rejected' on Page 2 and Apply Bold Style
//
// Demonstrates loading a PDF, locating the word "Approved" on the second page, replacing it with
// "Rejected", applying a bold font style, and saving the modified document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document using the high‑level API (Document).
        Document pdf = new Document(inputPath);

        // ---------------------------------------------------------------------
        // 1. Find the word "Approved" on page 2 and replace it with "Rejected".
        // ---------------------------------------------------------------------
        // Create an absorber that looks for the exact text "Approved".
        TextFragmentAbsorber absorber = new TextFragmentAbsorber("Approved");
        // Limit the search to page 2 only.
        pdf.Pages[2].Accept(absorber);

        // Replace each found fragment.
        foreach (TextFragment fragment in absorber.TextFragments)
        {
            // Change the text.
            fragment.Text = "Rejected";
            // Apply bold style – either set FontStyle or use a bold font.
            fragment.TextState.FontStyle = FontStyles.Bold;
            // (Optional) keep the original font size – it is preserved by default.
        }

        // Save the modified PDF.
        pdf.Save(outputPath);

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
