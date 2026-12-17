// Apply Bold Red Styling to a Tagged Paragraph in PDF
//
// Loads a tagged PDF, locates the first paragraph element in the structure tree, and applies bold
// font style and red foreground color using StructureTextState before saving the document.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "styled_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document has tagged content (IsTagged property does not exist)
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("Document is not tagged. No structure elements to modify.");
                return;
            }

            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;

            // Find the first paragraph element in the structure tree
            var paragraphs = taggedContent.RootElement.FindElements<ParagraphElement>(true);
            if (paragraphs.Count == 0)
            {
                Console.WriteLine("No paragraph elements found in the tagged structure.");
                return;
            }

            ParagraphElement targetParagraph = paragraphs[0];

            // Apply bold font style and red foreground color via StructureTextState
            // StructureTextState is read‑only, but its members are settable.
            targetParagraph.StructureTextState.FontStyle = FontStyles.Bold;
            targetParagraph.StructureTextState.ForegroundColor = Color.Red;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with styled text to '{outputPath}'.");
    }
}
