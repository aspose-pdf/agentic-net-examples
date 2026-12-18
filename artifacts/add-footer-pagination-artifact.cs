// Add Footer Artifact to Specific PDF Page
//
// Shows how to load a PDF, create a FooterArtifact (pagination footer) on page 6, and save the
// updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Artifacts), compile-tested before publishing.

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least six pages (1‑based indexing)
            if (doc.Pages.Count < 6)
            {
                Console.Error.WriteLine("The document does not contain page 6.");
                return;
            }

            // Create a FooterArtifact (type Pagination, subtype Footer) with the desired text
            FooterArtifact footer = new FooterArtifact
            {
                Text = "Page 6",
                // Optional: define font and size via TextState if needed
                // TextState = new TextState { Font = FontRepository.FindFont("Helvetica"), FontSize = 12 }
            };

            // Add the artifact to page six
            Page pageSix = doc.Pages[6];
            pageSix.Artifacts.Add(footer);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with footer artifact to '{outputPath}'.");
    }
}
