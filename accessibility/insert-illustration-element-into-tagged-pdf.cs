// Insert Illustration Element Before Paragraph in Tagged PDF
//
// Demonstrates how to use Aspose.Pdf to work with a PDF's tagged structure, create a FigureElement
// for an illustration, insert it before an existing paragraph, and save the updated tagged PDF.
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
        const string outputPath = "output_tagged.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Access tagged content and set basic properties
            ITaggedContent tagged = doc.TaggedContent;
            tagged.SetLanguage("en-US");
            tagged.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Root of the structure tree
            StructureElement root = tagged.RootElement;

            // Locate the first paragraph element in the root's children
            ParagraphElement firstParagraph = null;
            foreach (Element child in root.ChildElements)
            {
                if (child is ParagraphElement para)
                {
                    firstParagraph = para;
                    break;
                }
            }

            if (firstParagraph != null)
            {
                // Create a figure element (used for illustrations such as images or diagrams)
                FigureElement illustration = tagged.CreateFigureElement();
                illustration.AlternativeText = "Diagram illustrating the concept.";

                // Determine the index of the reference paragraph within the parent's child list
                int insertIndex = root.ChildElements.Cast<Element>().ToList().IndexOf(firstParagraph);
                if (insertIndex >= 0)
                {
                    // Insert the illustration before the identified paragraph
                    root.InsertChild(illustration, insertIndex);
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}
