// Replace 'Confidential' Text on Page 7 of a PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, limiting a text search to the bounds of page 7,
// replacing occurrences of the word "Confidential" with "Public", and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Drawing; // for Rectangle (fully qualified usage)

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 7 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 7)
            {
                Console.Error.WriteLine("The document does not contain page 7.");
                return;
            }

            // Get page 7
            Page page = doc.Pages[7];

            // Define a rectangle that covers the whole page (lower‑left (0,0) to upper‑right (width,height))
            Aspose.Pdf.Rectangle pageRect = new Aspose.Pdf.Rectangle(0, 0, page.PageInfo.Width, page.PageInfo.Height);

            // Configure search options to limit the search area to the page rectangle.
            // Use the constructor that accepts a Rectangle – this replaces the non‑existent LimitSearchArea / SearchArea properties.
            TextSearchOptions searchOpts = new TextSearchOptions(pageRect);

            // Create an absorber that looks for the exact word "Confidential"
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("Confidential")
            {
                TextSearchOptions = searchOpts
            };

            // Apply the absorber only to page 7
            page.Accept(absorber);

            // Replace each occurrence with the desired text (e.g., "Public")
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.Text = fragment.Text.Replace("Confidential", "Public");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
