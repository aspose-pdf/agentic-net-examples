// Replace Text in PDF Using Aspose.Pdf
//
// Demonstrates how to locate text‑show operators in a PDF and replace a specific string with a new
// one using Aspose.Pdf's TextFragmentAbsorber.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs ZUGFeRD operators), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath   = "input.pdf";
        const string outputPath  = "output.pdf";
        const string searchText  = "OldString";
        const string replaceText = "NewString";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Locate text‑show operators that contain the target string
                TextFragmentAbsorber absorber = new TextFragmentAbsorber(searchText);
                doc.Pages.Accept(absorber);

                // Replace each found fragment with the new string
                foreach (TextFragment fragment in absorber.TextFragments)
                {
                    fragment.Text = replaceText;
                }

                // Save the modified PDF (PDF format is the default)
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