// Add Italic Paragraph to Tagged PDF
//
// Shows how to load a PDF, create a paragraph structure element, apply an italic font style via
// StructureTextState, attach the element to the tagged structure tree, and save the updated tagged
// PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;
using Aspose.Pdf.Text; // needed for FontStyles

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_tagged.pdf";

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

            // Optional: set language and title for the tagged PDF
            taggedContent.SetLanguage("en-US");
            taggedContent.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Get the root of the structure tree (no cast required)
            StructureElement root = taggedContent.RootElement;

            // Create a new paragraph structure element via the factory
            ParagraphElement paragraph = taggedContent.CreateParagraphElement();

            // Set the visible text of the paragraph
            paragraph.SetText("This paragraph is italicized via StructureTextState.");

            // Apply italic font style using the read‑only StructureTextState property
            // FontStyles enum lives in Aspose.Pdf.Text and is a [Flags] enum.
            paragraph.StructureTextState.FontStyle = FontStyles.Italic;

            // Attach the new paragraph to the root of the structure tree
            root.AppendChild(paragraph);

            // Save the modified PDF (no PreSave call required)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}
