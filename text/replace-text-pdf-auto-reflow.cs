// Replace Text in PDF with Automatic Reflow
//
// Demonstrates loading a PDF, searching for the exact string "Total:" using TextFragmentAbsorber,
// replacing it with "Amount Due:" and saving the document, letting Aspose.Pdf automatically reflow
// the page content.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Search for the exact text "Total:" on all pages
                TextFragmentAbsorber absorber = new TextFragmentAbsorber("Total:");
                doc.Pages.Accept(absorber);

                // Replace each occurrence with "Amount Due:"
                foreach (TextFragment fragment in absorber.TextFragments)
                {
                    fragment.Text = "Amount Due:";
                }

                // Save the modified PDF; the engine automatically reflows content as needed
                doc.Save(outputPath);
            }

            Console.WriteLine($"Text replacement completed. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}