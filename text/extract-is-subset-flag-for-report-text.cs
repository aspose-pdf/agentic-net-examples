// Extract Font Subset Flag for Report Text in PDF
//
// Loads a PDF, extracts all text fragments, filters those containing the word "Report", and writes
// each fragment's page number together with the font's IsSubset property to a text file.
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
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "report_subsets.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdfPath))
        {
            // Absorb all text fragments from the document.
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            doc.Pages.Accept(absorber);

            // Prepare to write results.
            using (StreamWriter writer = new StreamWriter(outputTxtPath, false))
            {
                // Iterate over each extracted fragment.
                foreach (TextFragment fragment in absorber.TextFragments)
                {
                    // Check if the fragment contains the word "Report".
                    if (!string.IsNullOrEmpty(fragment.Text) && fragment.Text.Contains("Report"))
                    {
                        // Retrieve the page number via the Page property.
                        int pageNumber = fragment.Page.Number;

                        // Retrieve the subset flag from the fragment's font.
                        bool isSubset = fragment.TextState.Font?.IsSubset ?? false;

                        // Write page number and IsSubset flag.
                        writer.WriteLine($"Page {pageNumber}: IsSubset = {isSubset}");
                    }
                }
            }
        }

        Console.WriteLine($"Results written to '{outputTxtPath}'.");
    }
}
