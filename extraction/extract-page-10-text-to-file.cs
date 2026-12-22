// Extract Text from a Specific PDF Page
//
// Loads a PDF document, extracts the textual content of page 10 using Aspose.Pdf's TextAbsorber,
// and writes the result to an output text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "output.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdf))
            {
                // Ensure the document has at least 10 pages (1‑based indexing)
                if (doc.Pages.Count < 10)
                {
                    Console.Error.WriteLine("The document has fewer than 10 pages.");
                    return;
                }

                // Use TextAbsorber to extract the textual content of page 10.
                // TextAbsorber works across all supported Aspose.Pdf versions and does not rely on the ParagraphAbsorber API.
                TextAbsorber absorber = new TextAbsorber();
                absorber.Visit(doc.Pages[10]);

                // Write the extracted text to the output file.
                File.WriteAllText(outputTxt, absorber.Text);

                Console.WriteLine($"Text from page 10 saved to '{outputTxt}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
