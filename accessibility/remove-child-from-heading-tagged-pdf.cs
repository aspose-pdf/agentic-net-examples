// Remove a Child Element from a Heading in a Tagged PDF
//
// Demonstrates how to load a tagged PDF, locate a heading element in the logical structure, remove
// its first child using RemoveChild, and save the modified document.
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
            // Check if the document is tagged by verifying TaggedContent is not null
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("Document is not tagged. No logical structure to modify.");
                doc.Save(outputPath);
                return;
            }

            // Access the tagged content of the document
            ITaggedContent taggedContent = doc.TaggedContent;

            // Get the root of the structure tree
            StructureElement root = taggedContent.RootElement;

            // Find the first heading element (HeaderElement) in the structure tree
            var headings = root?.FindElements<HeaderElement>(true) ?? new System.Collections.Generic.List<HeaderElement>();
            HeaderElement heading = headings.Count > 0 ? headings[0] : null;

            if (heading == null)
            {
                Console.WriteLine("No heading element found in the structure.");
                doc.Save(outputPath);
                return;
            }

            // Ensure the heading has at least one child to remove
            if (heading.ChildElements.Count == 0)
            {
                Console.WriteLine("Heading element has no child elements to remove.");
                doc.Save(outputPath);
                return;
            }

            // Remove the first child element from the heading using the correct API.
            // StructureElement.RemoveChild expects the index of the child to remove.
            heading.RemoveChild(0);

            // Save the modified PDF
            doc.Save(outputPath);
            Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
        }
    }
}
