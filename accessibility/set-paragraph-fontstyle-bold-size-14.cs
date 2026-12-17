// Set Bold FontStyle and FontSize on Tagged Paragraph
//
// The example loads a PDF, creates a tagged paragraph element, applies a bold font style and a font
// size of 14 using StructureTextState, and saves the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;
using Aspose.Pdf.Text; // for FontStyles

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content API
            ITaggedContent taggedContent = doc.TaggedContent;

            // Ensure the document has a structure root
            StructureElement root = taggedContent.RootElement;

            // Create a new paragraph structure element
            ParagraphElement paragraph = taggedContent.CreateParagraphElement();
            paragraph.SetText("This paragraph is bold and uses font size 14.");

            // Apply text styling via StructureTextState (read‑only property with settable members)
            paragraph.StructureTextState.FontSize = 14f;
            paragraph.StructureTextState.FontStyle = FontStyles.Bold;

            // Attach the paragraph to the root element
            root.AppendChild(paragraph);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
