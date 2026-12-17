// Add Header Element to Tagged PDF
//
// Loads a tagged PDF, creates a level‑1 header element, attaches it to the structure tree, and
// saves the updated PDF.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content interface
            ITaggedContent tagged = doc.TaggedContent;

            // Get the root of the structure tree (no cast needed)
            StructureElement root = tagged.RootElement;

            // Create a level‑1 header element
            HeaderElement header = tagged.CreateHeaderElement(1);
            header.SetText("New Section Header");

            // Attach the header to the root element
            root.AppendChild(header);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}