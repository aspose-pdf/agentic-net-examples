// Extract Raw Text from PDF and Save to File
//
// Demonstrates loading a PDF with Aspose.Pdf, extracting the unformatted text from each page using
// TextAbsorber in Raw mode, concatenating the results, and writing them to a UTF-8 text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Accumulate extracted text from all pages
        StringBuilder sb = new StringBuilder();

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Use TextAbsorber in Raw mode to get the unformatted page content
                var absorber = new TextAbsorber();
                absorber.ExtractionOptions = new TextExtractionOptions(
                    TextExtractionOptions.TextFormattingMode.Raw);
                page.Accept(absorber);

                sb.Append(absorber.Text);
            }
        }

        // Write the concatenated result to a text file
        File.WriteAllText(outputPath, sb.ToString(), Encoding.UTF8);
        Console.WriteLine($"Extracted text saved to '{outputPath}'.");
    }
}
