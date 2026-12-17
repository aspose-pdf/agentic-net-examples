// Insert Tagged Paragraph into PDF Structure
//
// Demonstrates loading a PDF, accessing its logical structure, creating a paragraph element,
// inserting it as a child under a parent tag, and saving the modified document.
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content interface
            ITaggedContent tagged = doc.TaggedContent;

            // Get the root structure element (no cast required)
            StructureElement root = tagged.RootElement;

            // Choose a parent element under which to insert the new child.
            // For this example we use the root element itself as the parent.
            StructureElement parent = root;

            // Create a new paragraph element via the ITaggedContent factory
            ParagraphElement newParagraph = tagged.CreateParagraphElement();
            newParagraph.SetText("Inserted paragraph via InsertChild.");

            // Insert the new paragraph as the first child of the parent element.
            // InsertChild(Element element, int index) inserts at the specified position.
            parent.InsertChild(newParagraph, 0);

            // Save the modified PDF (no PreSave call needed)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with inserted structure element to '{outputPath}'.");
    }
}