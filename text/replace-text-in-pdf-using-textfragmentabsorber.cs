// Replace Text in PDF Using TextFragmentAbsorber
//
// Demonstrates loading a PDF, locating all occurrences of a word with TextFragmentAbsorber,
// replacing the text, and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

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

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Find all occurrences of the word "Invoice"
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("Invoice");
            doc.Pages.Accept(absorber);

            // Replace each found fragment with "Receipt"
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.Text = "Receipt";
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"All occurrences replaced and saved to '{outputPath}'.");
    }
}