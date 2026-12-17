// Enumerate Paragraph Child Elements and Save IDs to JSON
//
// Demonstrates how to locate a ParagraphElement in a tagged PDF, iterate its child structure
// elements, collect their IDs, and write the list to a JSON file.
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
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputJson = "paragraph_child_ids.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Access tagged content
                ITaggedContent tagged = doc.TaggedContent;
                if (tagged == null || tagged.RootElement == null)
                {
                    Console.WriteLine("Document is not tagged or has no root element.");
                    return;
                }

                // Find the first ParagraphElement in the structure tree
                ParagraphElement? paragraph = null;
                var paragraphs = tagged.RootElement.FindElements<ParagraphElement>(true);
                if (paragraphs != null && paragraphs.Count > 0)
                    paragraph = (ParagraphElement)paragraphs[0];

                if (paragraph == null)
                {
                    Console.WriteLine("No paragraph element found.");
                    return;
                }

                // Get child elements of the paragraph
                ElementList children = paragraph.ChildElements;
                List<string> ids = new List<string>();

                foreach (Element child in children)
                {
                    if (child is StructureElement se && !string.IsNullOrEmpty(se.ID))
                        ids.Add(se.ID);
                }

                // Serialize IDs to JSON and write to file
                string json = JsonSerializer.Serialize(ids, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(outputJson, json);
                Console.WriteLine($"Child element IDs saved to '{outputJson}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
