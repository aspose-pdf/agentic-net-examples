// Copy Graphics Operators from One PDF Page to Another
//
// Shows how to load a PDF, extract the drawing operators from page 46 and add them to page 47 using
// Aspose.Pdf, then save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Vector graphics), compile-tested before publishing.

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
            // Verify that the document has at least 47 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 47)
            {
                Console.Error.WriteLine("The document does not contain page 47.");
                return;
            }

            // Get source (page 46) and target (page 47) pages
            Page sourcePage = doc.Pages[46];
            Page targetPage = doc.Pages[47];

            // Copy all drawing operators (graphics) from the source page to the target page.
            // The Operators collection is accessed via the Contents property.
            foreach (Operator op in sourcePage.Contents)
            {
                // Adding the operator directly copies the drawing command.
                // If a deep clone is required, use op.Clone() (available in newer versions).
                targetPage.Contents.Add(op);
            }

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
