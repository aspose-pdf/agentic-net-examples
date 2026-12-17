// Set Generic Alternative Text for All Images in a Tagged PDF
//
// Loads a PDF, traverses its tagged structure to locate all FigureElement (image) nodes, assigns a
// generic AlternativeText, and saves the updated document.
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
        const string outputPath = "output_tagged.pdf";
        const string genericAlt = "Image description";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Access the tagged content of the document
                ITaggedContent tagged = doc.TaggedContent;

                // Get the root structure element (no cast required)
                StructureElement root = tagged.RootElement;

                // Recursively find all FigureElement nodes (image figures)
                var figures = root.FindElements<FigureElement>(true);

                // Set a generic alternative text for each figure
                foreach (FigureElement fig in figures)
                {
                    fig.AlternativeText = genericAlt;
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}