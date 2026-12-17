// Add Caption to Image Figure in Tagged PDF
//
// Loads a PDF, accesses its logical structure tree, creates a paragraph element as a caption,
// inserts it as the first child of a FigureElement (image) to improve accessibility, and saves the
// updated tagged PDF.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output_tagged.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Access tagged content
            ITaggedContent tagged = doc.TaggedContent;
            tagged.SetLanguage("en-US");
            tagged.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Root of the logical structure tree
            StructureElement root = tagged.RootElement;

            // Locate the first image tag (FigureElement) in the structure tree
            FigureElement imageFigure = root.FindElements<FigureElement>(true).FirstOrDefault();

            if (imageFigure != null)
            {
                // Create a caption as a ParagraphElement
                ParagraphElement caption = tagged.CreateParagraphElement();
                caption.SetText("Figure 1: Sample image caption.");

                // Insert the caption as the first child of the image figure
                // InsertChild(Element element, int index) inserts at the specified position
                imageFigure.InsertChild(caption, 0);
            }
            else
            {
                Console.WriteLine("No image tag (FigureElement) found in the document.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}