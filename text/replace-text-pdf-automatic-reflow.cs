// Replace Text in PDF with Automatic Reflow
//
// Shows how to load a PDF, search for a specific string, replace it, let Aspose.Pdf automatically
// re‑arrange surrounding objects, and save the updated document.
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
        const string searchText = "CompanyName";
        const string replaceText = "Acme Corp";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Find all occurrences of the target text
            TextFragmentAbsorber absorber = new TextFragmentAbsorber(searchText);
            absorber.TextSearchOptions = new TextSearchOptions(true); // enable whole word search
            doc.Pages.Accept(absorber);

            // Replace each found fragment; Aspose.Pdf automatically reflows surrounding content
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.Text = replaceText;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Replaced \"{searchText}\" with \"{replaceText}\" and saved to \"{outputPath}\".");
    }
}