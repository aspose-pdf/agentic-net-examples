// Add Accessible Paragraph Tag to PDF
//
// Demonstrates loading a PDF, preserving its existing tags, creating a new paragraph element in the
// logical structure tree, and saving the document with the added tag.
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

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Access existing tagged content; tags are preserved automatically
                ITaggedContent tagged = doc.TaggedContent;

                // Retrieve the root of the structure tree (no cast needed)
                StructureElement root = tagged.RootElement;

                // Create a new paragraph element and set its text
                ParagraphElement newParagraph = tagged.CreateParagraphElement();
                newParagraph.SetText("This is an added accessible paragraph.");

                // Append the new paragraph to the root element
                root.AppendChild(newParagraph);

                // Save the PDF with the new tag
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with new tag: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}