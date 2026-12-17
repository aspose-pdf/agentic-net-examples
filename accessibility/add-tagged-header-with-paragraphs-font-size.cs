// Add Header with Paragraphs and Font Sizes to Tagged PDF
//
// Loads an existing PDF, creates a tagged header element with two paragraph children, applies
// different font sizes via StructureTextState, and saves the updated document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content (creates a tagged structure if none exists)
            ITaggedContent taggedContent = doc.TaggedContent;

            // Optional accessibility settings
            taggedContent.SetLanguage("en-US");
            taggedContent.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Root of the structure tree
            StructureElement root = taggedContent.RootElement;

            // Create a header element (level 1)
            HeaderElement header = taggedContent.CreateHeaderElement(1);
            header.SetText("Document Header");
            // Apply font size via StructureTextState (correct API)
            header.StructureTextState.FontSize = 20f;

            // Append the header to the root
            root.AppendChild(header);

            // First paragraph child with its own font size
            ParagraphElement para1 = taggedContent.CreateParagraphElement();
            para1.SetText("This is the first paragraph under the header.");
            para1.StructureTextState.FontSize = 12f;
            header.AppendChild(para1);

            // Second paragraph child with a different font size
            ParagraphElement para2 = taggedContent.CreateParagraphElement();
            para2.SetText("This is the second paragraph, slightly larger for emphasis.");
            para2.StructureTextState.FontSize = 14f;
            header.AppendChild(para2);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with header and paragraphs to '{outputPath}'.");
    }
}
