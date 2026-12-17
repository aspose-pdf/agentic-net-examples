// Export PDF Structure Hierarchy to JSON
//
// Shows how to access the root structure element of a tagged PDF, build a serializable model of its
// logical structure, and save the hierarchy as an indented JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string jsonPath  = "structure.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content interface; if null the PDF is not tagged
            ITaggedContent tagged = doc.TaggedContent;
            if (tagged == null)
            {
                Console.WriteLine("Document is not tagged. No structure hierarchy to export.");
                return;
            }

            // Retrieve the root structure element (no cast required)
            StructureElement root = tagged.RootElement;

            // Build a serializable model of the hierarchy
            StructureNode model = BuildElementModel(root);

            // Serialize the model to indented JSON
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(model, jsonOptions);

            // Write JSON to file
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"Structure hierarchy saved to '{jsonPath}'.");
        }
    }

    // DTO representing a structure element for JSON output
    private class StructureNode
    {
        public string? Type { get; set; }
        public string? ActualText { get; set; }
        public string? AlternativeText { get; set; }
        public List<StructureNode> Children { get; set; } = new List<StructureNode>();
    }

    // Recursively convert Aspose structure elements into the DTO
    private static StructureNode BuildElementModel(StructureElement element)
    {
        var node = new StructureNode
        {
            Type            = element.GetType().Name,
            ActualText      = element.ActualText,
            AlternativeText = element.AlternativeText
            // Language property is not available in all versions; omitted intentionally
        };

        // Iterate over child elements using the correct ChildElements property
        foreach (Element child in element.ChildElements)
        {
            if (child is StructureElement se)
            {
                node.Children.Add(BuildElementModel(se));
            }
        }

        return node;
    }
}
