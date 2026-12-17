// Remove First Child from List Elements in Tagged PDF
//
// Demonstrates how to load a tagged PDF, locate List elements in the logical structure, remove
// their first child element using RemoveChild, and save the modified document.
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
            // Access the tagged content (document must be tagged)
            ITaggedContent taggedContent = doc.TaggedContent;
            if (taggedContent == null)
            {
                Console.Error.WriteLine("Document does not contain tagged content.");
                return;
            }

            // Root of the logical structure tree
            StructureElement root = taggedContent.RootElement;

            // Find all List elements in the structure (e.g., bullet or numbered lists)
            var listElements = root.FindElements<ListElement>(true);

            foreach (ListElement list in listElements)
            {
                // Example: remove the first child element of each list, if any
                if (list.ChildElements.Count > 0)
                {
                    // RemoveChild expects an index, not an Element instance
                    list.RemoveChild(0);
                    Console.WriteLine("Removed the first child element from a ListElement.");
                }
            }

            // Save the modified PDF (no PreSave required)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
