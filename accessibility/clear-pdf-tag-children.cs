// Clear Tagged Structure Children in a PDF
//
// Demonstrates loading a PDF, accessing its logical structure tree, removing all child elements
// from a tag, and saving the modified document.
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
        const string outputPath = "output_cleared.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document contains a logical structure tree
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("Document is not tagged. No logical structure to clear.");
                return;
            }

            // Access the tagged content (logical structure)
            ITaggedContent taggedContent = doc.TaggedContent;

            // Get the root element of the structure tree
            StructureElement root = taggedContent.RootElement;

            // Remove all child elements from the root (or any other element you target)
            root.ClearChilds();

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged structure cleared and saved to '{outputPath}'.");
    }
}
