// Add Paragraph with Custom Font Size and Style to Tagged PDF
//
// The example loads an existing PDF, creates a paragraph structure element, sets its font size and
// bold style via StructureTextState, attaches it to the document's tagged structure tree, and saves
// the result.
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
        const string outputPath = "tagged_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;

            // Ensure the document is marked as tagged (if not, this will create the structure)
            StructureElement root = taggedContent.RootElement;

            // Create a new paragraph structure element via the factory
            ParagraphElement paragraph = taggedContent.CreateParagraphElement();

            // Set the visible text of the paragraph
            paragraph.SetText("This is a paragraph with custom font size and style.");

            // Configure font size and style using StructureTextState (the correct API)
            paragraph.StructureTextState.FontSize = 14f;                     // 14 points
            paragraph.StructureTextState.FontStyle = FontStyles.Bold;      // Bold style

            // Attach the paragraph to the root of the structure tree
            root.AppendChild(paragraph);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}
