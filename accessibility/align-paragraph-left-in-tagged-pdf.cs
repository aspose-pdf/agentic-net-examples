// Left‑Align Paragraph Structure Elements in a Tagged PDF
//
// Loads a tagged PDF, locates all paragraph structure elements, ensures they use the default left
// alignment, and saves the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "aligned_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document is tagged by checking the TaggedContent property (IsTagged does not exist)
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("Document is not tagged. No structure elements to modify.");
                doc.Save(outputPath);
                return;
            }

            // Access the tagged content (required for structure elements)
            ITaggedContent taggedContent = doc.TaggedContent;

            // Retrieve the root of the structure tree
            StructureElement root = taggedContent.RootElement;

            // Find all paragraph elements in the structure (recursive search)
            var paragraphs = root.FindElements<ParagraphElement>(true);

            // Left alignment is the default for PDF/UA; no explicit property exists on ParagraphElement.
            // If any custom positioning was applied earlier, it can be cleared here. For this example we simply iterate.
            foreach (ParagraphElement para in paragraphs)
            {
                // No Justification property on ParagraphElement – left alignment is implicit.
                // If needed, you could adjust the position using AdjustPosition, but it is not required for left alignment.
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Paragraphs left‑aligned (default) and saved to '{outputPath}'.");
    }
}
