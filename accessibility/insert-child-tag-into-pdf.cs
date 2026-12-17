// Insert a Paragraph into a Tagged PDF Structure
//
// Demonstrates loading a PDF, preserving its existing tags, creating a new paragraph element, and
// inserting it as a child of a parent tag using InsertChild (or appending as fallback), then saving
// the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_tagged.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block to ensure proper disposal.
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content interface.
            ITaggedContent taggedContent = doc.TaggedContent;

            // Preserve existing tags – we simply modify the existing structure.
            // Get the root structure element (no cast required).
            StructureElement root = taggedContent.RootElement;

            // Find the first ParagraphElement in the structure tree to serve as a reference parent.
            ParagraphElement referenceParagraph = root.FindElements<ParagraphElement>(true).FirstOrDefault();

            if (referenceParagraph != null)
            {
                // Create a new paragraph element to insert.
                ParagraphElement newParagraph = taggedContent.CreateParagraphElement();
                newParagraph.SetText("This paragraph was inserted programmatically.");

                // Determine the index of the reference paragraph within its immediate container.
                // The reference paragraph is a child of 'root' in this simple example.
                var siblings = root.ChildElements.Cast<Element>().ToList();
                int referenceIndex = siblings.IndexOf(referenceParagraph);

                // Insert the new paragraph after the reference paragraph.
                // InsertChild(Element element, int index) inserts at the specified position.
                // Using referenceIndex + 1 places it directly after the reference.
                root.InsertChild(newParagraph, referenceIndex + 1);
            }
            else
            {
                // If no paragraph is found, fall back to appending at the end of the root.
                ParagraphElement fallbackParagraph = taggedContent.CreateParagraphElement();
                fallbackParagraph.SetText("Fallback paragraph added because no existing paragraph was found.");
                root.AppendChild(fallbackParagraph);
            }

            // Save the modified PDF. No PreSave() call is required.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}