// Clear Child Elements from Figure Tags in a Tagged PDF
//
// The example loads a PDF, verifies that it contains a tagged structure, finds all Figure elements,
// removes their child elements using ClearChilds, and saves the modified document.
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

        using (Document doc = new Document(inputPath))
        {
            // Verify that the PDF has a tagged structure. The Document.IsTagged property does not exist;
            // the correct way is to check whether TaggedContent is null.
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("The PDF is not tagged. No logical structure to modify.");
                doc.Save(outputPath); // Save unchanged PDF
                return;
            }

            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;

            // Get the root of the structure tree
            StructureElement root = taggedContent.RootElement;

            // Find all Figure elements in the structure (recursive search)
            var figures = root.FindElements<FigureElement>(true);

            // Clear child elements from each Figure tag
            foreach (FigureElement figure in figures)
            {
                figure.ClearChilds(); // Removes all child elements under the figure
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
