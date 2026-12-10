using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators; // needed for Operator type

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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 23 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 23)
            {
                Console.Error.WriteLine("The document must contain at least 23 pages.");
                return;
            }

            // Get source (page 22) and target (page 23) pages
            Page sourcePage = doc.Pages[22];
            Page targetPage = doc.Pages[23];

            // Copy the content operators from the source page to the target page.
            // This effectively copies all graphics (and any other drawing commands) that were
            // present on page 22 onto page 23.
            foreach (Operator op in sourcePage.Contents)
            {
                targetPage.Contents.Add(op);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
