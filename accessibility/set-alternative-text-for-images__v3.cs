// Set Alternative Text for Images in a Tagged PDF
//
// Loads a PDF, traverses its tagged structure to locate all Figure (image) elements, assigns a
// unique alternative text to each for accessibility, and saves the updated document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output_tagged.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF and access its tagged content
        using (Document doc = new Document(inputPath))
        {
            ITaggedContent taggedContent = doc.TaggedContent;

            // Root element of the structure tree
            StructureElement root = taggedContent.RootElement;

            // Find all image elements (FigureElement) recursively
            var figureElements = root.FindElements<FigureElement>(true);

            int index = 1;
            foreach (FigureElement figure in figureElements)
            {
                // Assign a distinct alternative text to each image
                figure.AlternativeText = $"Image {index} description";
                index++;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}