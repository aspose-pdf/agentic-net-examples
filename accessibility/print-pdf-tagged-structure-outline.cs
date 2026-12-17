// Extract PDF Structure Outline from Tagged Content
//
// Shows how to load a tagged PDF with Aspose.Pdf, obtain the root structure element, and
// recursively walk the logical structure tree to produce a plain‑text outline of the document
// hierarchy.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document is tagged (IsTagged property does not exist)
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("The PDF is not a tagged document.");
                return;
            }

            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;

            // Obtain the root structure element (no cast required)
            StructureElement root = taggedContent.RootElement;

            Console.WriteLine("Document Structure Outline:");
            WalkStructure(root, 0);
        }
    }

    // Recursively walk the structure tree and write an indented outline
    static void WalkStructure(StructureElement element, int depth)
    {
        // Indentation based on depth
        string indent = new string(' ', depth * 2);

        // Use the element type name and its actual text (if any) for the outline line
        string text = element.ActualText ?? string.Empty;
        Console.WriteLine($"{indent}{element.GetType().Name}: {text}");

        // Iterate over child elements using the ChildElements property
        foreach (Element child in element.ChildElements)
        {
            if (child is StructureElement childStruct)
            {
                WalkStructure(childStruct, depth + 1);
            }
        }
    }
}
