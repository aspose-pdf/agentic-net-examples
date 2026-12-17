// Export PDF Tagged Structure Hierarchy to Text
//
// Opens a PDF, checks for tagged content, retrieves the root structure element, and writes the
// logical structure tree as an indented plain‑text file.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "structure.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document contains a tagged structure
            // The Document.IsTagged property does not exist; use a null‑check on TaggedContent instead.
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("The PDF is not tagged. No structure tree to export.");
                return;
            }

            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;

            // Retrieve the root structure element (no cast required)
            StructureElement root = taggedContent.RootElement;

            // Write the hierarchy to a plain‑text file
            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                WriteElement(root, 0, writer);
            }

            Console.WriteLine($"Structure hierarchy exported to '{outputPath}'.");
        }
    }

    // Recursively writes each structure element with indentation
    static void WriteElement(StructureElement element, int depth, StreamWriter writer)
    {
        string indent = new string(' ', depth * 2);
        string line   = $"{indent}{element.GetType().Name}";

        // Include visible text if present
        if (!string.IsNullOrEmpty(element.ActualText))
            line += $" - Text: \"{element.ActualText}\"";

        // Include alternative text if present
        if (!string.IsNullOrEmpty(element.AlternativeText))
            line += $" - Alt: \"{element.AlternativeText}\"";

        writer.WriteLine(line);

        // Iterate over child elements using the correct ChildElements property
        foreach (Element child in element.ChildElements)
        {
            if (child is StructureElement se)
                WriteElement(se, depth + 1, writer);
        }
    }
}
