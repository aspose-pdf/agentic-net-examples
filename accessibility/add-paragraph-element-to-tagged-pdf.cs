// Add Paragraph Element to Tagged PDF
//
// Shows how to load a PDF, create a paragraph structure element via ITaggedContent, attach it to
// the tagged structure tree, and save the PDF with updated accessibility information.
//
// Aspose.PDF for .NET 26.11.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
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

            // Optional: set language and title for the tagged PDF
            taggedContent.SetLanguage("en-US");
            taggedContent.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Get the root of the structure tree (no cast required)
            StructureElement root = taggedContent.RootElement;

            // Create a new paragraph element via the ITaggedContent factory
            ParagraphElement paragraph = taggedContent.CreateParagraphElement();

            // Set the visible text of the paragraph
            paragraph.SetText("This paragraph was added programmatically to make the PDF accessible.");

            // Attach the paragraph to the root of the structure tree
            root.AppendChild(paragraph); // AppendChild with a single argument is the correct form

            // Save the modified PDF (no PreSave call needed)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}