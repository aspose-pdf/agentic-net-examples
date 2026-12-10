// Replace Text on Specific PDF Page with Bold Formatting
//
// Shows how to load a PDF, locate the word "Draft" on page eight, replace it with "Final" while
// applying bold formatting, count the replacements, and save the modified document.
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

        // Load the PDF document.
        Document pdfDocument = new Document(inputPath);

        const string searchText = "Draft";
        const string replaceText = "Final";
        const int targetPage = 8;

        // Verify that the requested page exists.
        if (targetPage < 1 || targetPage > pdfDocument.Pages.Count)
        {
            Console.Error.WriteLine($"Page {targetPage} does not exist in the document.");
            return;
        }

        // Search for the word "Draft" on the specified page.
        TextFragmentAbsorber absorber = new TextFragmentAbsorber(searchText);
        pdfDocument.Pages[targetPage].Accept(absorber);

        int replacements = 0;
        foreach (TextFragment fragment in absorber.TextFragments)
        {
            // Apply bold formatting by modifying the existing TextState instance.
            fragment.TextState.Font = FontRepository.FindFont("Arial");
            fragment.TextState.FontStyle = FontStyles.Bold;
            fragment.TextState.FontSize = 12;

            // Replace the text.
            fragment.Text = replaceText;
            replacements++;
        }

        // Save the modified PDF.
        pdfDocument.Save(outputPath);

        Console.WriteLine($"Replacements made on page {targetPage}: {replacements}");
        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
