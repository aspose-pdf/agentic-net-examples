// Add Accessible Paragraph to PDF Using Tagged Content
//
// Demonstrates loading a PDF, creating a paragraph structure element via the ITaggedContent
// interface, attaching it to the tagged structure tree, and saving the document as an accessible
// PDF.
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
        const string outputPath = "output_tagged.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content interface
            ITaggedContent tagged = doc.TaggedContent;

            // Optional: set language and title for the tagged PDF
            tagged.SetLanguage("en-US");
            tagged.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Get the root element of the structure tree (no cast required)
            StructureElement root = tagged.RootElement;

            // Create a new paragraph element via the ITaggedContent factory
            ParagraphElement paragraph = tagged.CreateParagraphElement();

            // Set the visible text of the paragraph
            paragraph.SetText("This is an added accessible paragraph.");

            // Attach the paragraph to the root of the structure tree
            root.AppendChild(paragraph);

            // Save the modified PDF (no PreSave call needed)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}