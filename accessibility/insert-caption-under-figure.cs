// Add Captions to Figures in a Tagged PDF
//
// The example loads a PDF, accesses its tagged structure, finds all figure elements, inserts a
// paragraph caption under each figure, and saves the modified document.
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

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Access tagged content; if none, just save the original PDF
                ITaggedContent tagged = doc.TaggedContent;
                if (tagged == null)
                {
                    Console.WriteLine("Document is not tagged. No structure to modify.");
                    doc.Save(outputPath);
                    return;
                }

                // Root of the structure tree
                StructureElement root = tagged.RootElement;

                // Find all FigureElements recursively
                var figures = root.FindElements<FigureElement>(true);
                Console.WriteLine($"Found {figures.Count} figure element(s).");

                int captionIndex = 1;
                foreach (FigureElement fig in figures)
                {
                    // Create a paragraph element as the caption
                    ParagraphElement caption = tagged.CreateParagraphElement();
                    caption.SetText($"Figure {captionIndex}: Caption describing the image.");

                    // Insert the caption under the figure element
                    fig.AppendChild(caption); // AppendChild with one argument (default bool)

                    Console.WriteLine($"Added caption to Figure {captionIndex}.");
                    captionIndex++;
                }

                // Generate a simple console report of the structure after modifications
                Console.WriteLine("Structure after modifications:");
                WalkStructure(root, 0);

                // Save the modified PDF
                doc.Save(outputPath);
                Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    // Recursive traversal to display the structure hierarchy
    static void WalkStructure(StructureElement element, int depth)
    {
        string indent = new string(' ', depth * 2);
        string typeName = element.GetType().Name;
        string text = element.ActualText ?? string.Empty;
        Console.WriteLine($"{indent}{typeName}: {text}");

        foreach (Element child in element.ChildElements)
        {
            if (child is StructureElement se)
                WalkStructure(se, depth + 1);
        }
    }
}