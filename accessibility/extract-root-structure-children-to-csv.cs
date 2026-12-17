// Extract Root Structure Child Types to CSV
//
// Shows how to load a tagged PDF with Aspose.Pdf, retrieve the root structure element, enumerate
// its immediate child elements, and write their type names to a CSV file.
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
        const string inputPdf = "input.pdf";
        const string outputCsv = "child_elements.csv";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Verify that the document contains a tagged structure by checking TaggedContent
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("The PDF is not tagged. No structure tree available.");
                return;
            }

            // Access the tagged content interface
            ITaggedContent tagged = doc.TaggedContent;

            // Retrieve the root structure element (no cast required)
            StructureElement root = tagged.RootElement;

            // Write immediate child element types to a CSV file
            using (StreamWriter writer = new StreamWriter(outputCsv))
            {
                writer.WriteLine("Index,ElementType"); // CSV header

                int index = 1;
                foreach (Element child in root.ChildElements)
                {
                    // Consider only structure elements (ignore other possible element types)
                    if (child is StructureElement)
                    {
                        string typeName = child.GetType().Name;
                        writer.WriteLine($"{index},{typeName}");
                        index++;
                    }
                }
            }

            Console.WriteLine($"Child element types saved to '{outputCsv}'.");
        }
    }
}
