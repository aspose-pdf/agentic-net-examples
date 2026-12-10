// Replace Text in PDF Using Aspose.Pdf
//
// Demonstrates loading a PDF, searching for specific text with a case‑insensitive absorber,
// replacing each occurrence, and saving the modified document.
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
        const string sourcePath = "source.pdf";
        const string outputPath = "modified.pdf";
        const string searchText = "Old Text";
        const string replaceText = "New Text";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        try
        {
            // Load the PDF document.
            Document pdf = new Document(sourcePath);

            // Configure a text absorber to find the text (case‑insensitive).
            TextFragmentAbsorber absorber = new TextFragmentAbsorber(searchText);
            absorber.TextSearchOptions = new TextSearchOptions(false); // false => case‑insensitive

            // Search the document.
            pdf.Pages.Accept(absorber);

            // Replace each occurrence.
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.Text = replaceText;
            }

            // Save the modified PDF.
            pdf.Save(outputPath);
            Console.WriteLine($"Text replaced and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
