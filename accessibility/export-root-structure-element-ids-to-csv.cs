// Enumerate child elements of the root structure using ElementList and export their IDs to a CSV
// file.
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
        const string csvPath   = "structure_ids.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // The presence of TaggedContent indicates a tagged PDF.
                if (doc.TaggedContent == null)
                {
                    Console.WriteLine("Document is not tagged. No structure tree available.");
                    return;
                }

                ITaggedContent tagged = doc.TaggedContent;
                // Root element of the logical structure tree.
                var root = tagged.RootElement;
                if (root == null)
                {
                    Console.WriteLine("Tagged PDF does not contain a root structure element.");
                    return;
                }

                // ChildElements returns an ElementList.
                ElementList children = root.ChildElements;

                using (StreamWriter writer = new StreamWriter(csvPath))
                {
                    // CSV header
                    writer.WriteLine("Id");

                    // Enumerate child elements and write their IDs.
                    foreach (Element child in children)
                    {
                        // Only StructureElement (and its derived types) expose the ID property.
                        if (child is StructureElement se)
                        {
                            writer.WriteLine(se.ID ?? string.Empty);
                        }
                        else
                        {
                            // For non‑structure elements write an empty value to keep CSV rows aligned.
                            writer.WriteLine(string.Empty);
                        }
                    }
                }

                Console.WriteLine($"Exported {children.Count} child IDs to '{csvPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
