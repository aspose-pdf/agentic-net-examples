// Remove Paragraph Element from PDF Logical Structure
//
// Loads a PDF, accesses its tagged logical structure, finds the first paragraph element, removes it
// from the structure tree, and saves the updated document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content (structure tree)
            ITaggedContent tagged = doc.TaggedContent;
            if (tagged == null)
            {
                Console.WriteLine("Document is not tagged. No structure to modify.");
                doc.Save(outputPath);
                return;
            }

            // Root element of the logical structure
            StructureElement root = tagged.RootElement;

            // Find the first ParagraphElement in the tree (example target)
            ParagraphElement paraToRemove = root.FindElements<ParagraphElement>(true).FirstOrDefault();

            if (paraToRemove != null)
            {
                // Determine its direct parent in the structure tree
                StructureElement parent = paraToRemove.ParentElement as StructureElement;
                if (parent != null)
                {
                    // Remove the element itself (Remove() removes it from its parent)
                    paraToRemove.Remove();
                    Console.WriteLine("Paragraph element removed from the structure.");
                }
                else
                {
                    Console.WriteLine("Parent element not found; cannot remove.");
                }
            }
            else
            {
                Console.WriteLine("No ParagraphElement found to remove.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
