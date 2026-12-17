// Enumerate PDF Structure Children and Export to JSON
//
// The example loads a tagged PDF, iterates over the root structure element's child elements using
// the ElementList, extracts key accessibility properties, and writes the information to a formatted
// JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    // Simple DTO for JSON serialization of a structure element
    public class StructureElementInfo
    {
        public string? ElementType { get; set; }
        public string? ActualText { get; set; }
        public string? AlternativeText { get; set; }
    }

    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "structure_children.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document is tagged; otherwise there is no structure tree
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("The PDF is not tagged. No structure elements to enumerate.");
                return;
            }

            // Access the tagged content API
            ITaggedContent taggedContent = doc.TaggedContent;

            // Get the root structure element (no cast required)
            StructureElement root = taggedContent.RootElement;

            // ChildElements returns an ElementList which implements IEnumerable<Element>
            ElementList children = root.ChildElements;

            // Prepare a list to hold serializable information
            List<StructureElementInfo> childInfoList = new List<StructureElementInfo>();

            foreach (Element child in children)
            {
                // Only StructureElement-derived objects carry the properties we need
                if (child is StructureElement se)
                {
                    childInfoList.Add(new StructureElementInfo
                    {
                        ElementType = se.GetType().Name,
                        ActualText = se.ActualText,
                        AlternativeText = se.AlternativeText
                    });
                }
            }

            // Serialize the list to JSON with indentation for readability
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(childInfoList, jsonOptions);

            // Write JSON to the output file
            File.WriteAllText(outputJsonPath, json);
            Console.WriteLine($"Child elements written to '{outputJsonPath}'.");
        }
    }
}
