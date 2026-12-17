// Set Alternative Text for Images in a Tagged PDF
//
// Loads a PDF, checks for tagged content, finds all image (FigureElement) objects, assigns a
// descriptive alternative text, and saves the updated document.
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
        const string altText = "Descriptive alternate text for image";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content (structure tree)
            ITaggedContent tagged = doc.TaggedContent;
            if (tagged == null)
            {
                Console.WriteLine("Document is not tagged. No structure elements to process.");
                doc.Save(outputPath);
                return;
            }

            // Root element of the structure tree
            StructureElement root = tagged.RootElement;

            // Recursively find all FigureElement objects (image elements)
            var figures = root.FindElements<FigureElement>(true);

            // Set alternative text for each image element
            foreach (FigureElement fig in figures)
            {
                fig.AlternativeText = altText;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}