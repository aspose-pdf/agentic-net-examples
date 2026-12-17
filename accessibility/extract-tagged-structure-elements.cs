// Extract Tagged PDF Structure Elements to Text Files
//
// The example loads a PDF, checks for tagged content, traverses the logical structure tree, and
// writes each element's text to separate .txt files in an output folder.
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
        const string outputFolder = "ExtractedElements";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // The Document.IsTagged property does not exist. Use a null‑check on TaggedContent instead.
                if (doc.TaggedContent == null)
                {
                    Console.WriteLine("Document is not tagged. No structure to extract.");
                    return;
                }

                ITaggedContent tagged = doc.TaggedContent;
                StructureElement root = tagged.RootElement;

                int counter = 0;
                TraverseAndSave(root, outputFolder, ref counter);
            }

            Console.WriteLine("Extraction completed.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    static void TraverseAndSave(StructureElement element, string folder, ref int index)
    {
        // Write element's text if it has any
        string text = element.ActualText ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(text))
        {
            string fileName = $"{element.GetType().Name}_{index}.txt";
            string filePath = Path.Combine(folder, fileName);
            File.WriteAllText(filePath, text);
            index++;
        }

        // Recursively process child elements
        foreach (Element child in element.ChildElements)
        {
            if (child is StructureElement se)
                TraverseAndSave(se, folder, ref index);
        }
    }
}
