// Remove Caption from Image Tag in Tagged PDF
//
// Loads a PDF, accesses its tagged logical structure, finds FigureElements (images), removes the
// first ParagraphElement caption child, and saves the modified document.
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
            // Check if the PDF is tagged by verifying TaggedContent is not null
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("The PDF is not tagged. No logical structure to edit.");
                return;
            }

            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;

            // Root of the logical structure tree
            StructureElement root = taggedContent.RootElement;

            // Find all image tags (FigureElement) in the structure tree, recursively
            var figures = root.FindElements<FigureElement>(true);

            foreach (FigureElement figure in figures)
            {
                // Look for a caption child – conventionally a ParagraphElement directly under the FigureElement
                ParagraphElement caption = null;
                foreach (Element child in figure.ChildElements)
                {
                    if (child is ParagraphElement para)
                    {
                        // Simple heuristic: treat the first ParagraphElement as the caption
                        caption = para;
                        break;
                    }
                }

                // If a caption was found, remove it from the FigureElement
                if (caption != null)
                {
                    // RemoveChild expects an index; using caption.Remove() is simpler
                    caption.Remove();
                    Console.WriteLine("Removed a caption from an image tag.");
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
            Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
        }
    }
}
