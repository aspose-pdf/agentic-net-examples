// Remove Caption from Figure Element in Tagged PDF
//
// Loads a PDF, accesses its tagged logical structure, finds the first Figure element, removes its
// caption (Paragraph) child, and saves the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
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
            // Check whether the document contains a tagged structure
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("Document is not tagged. No logical structure to modify.");
                doc.Save(outputPath);
                return;
            }

            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;

            // Get the root of the logical structure tree
            StructureElement root = taggedContent.RootElement;

            // Find the first Figure element in the structure (recursive search)
            FigureElement figure = root.FindElements<FigureElement>(true).FirstOrDefault();
            if (figure == null)
            {
                Console.WriteLine("No Figure element found in the document.");
                doc.Save(outputPath);
                return;
            }

            // Locate a caption child within the figure.
            // For demonstration we treat the first ParagraphElement child as the caption.
            ParagraphElement caption = null;
            foreach (Element child in figure.ChildElements)
            {
                if (child is ParagraphElement para)
                {
                    caption = para;
                    break;
                }
            }

            if (caption != null)
            {
                // Remove the caption from the figure.
                // RemoveChild expects an index, so we obtain the index of the caption.
                int captionIndex = figure.ChildElements.Cast<Element>().ToList().IndexOf(caption);
                if (captionIndex >= 0)
                {
                    figure.RemoveChild(captionIndex);
                }
                else
                {
                    // Fallback – remove the element itself.
                    caption.Remove();
                }
                Console.WriteLine("Caption removed from figure.");
            }
            else
            {
                Console.WriteLine("No caption child found within the figure.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
