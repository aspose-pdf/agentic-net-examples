// Add Header Element with Styling to Tagged PDF
//
// Shows how to load a PDF, create a level‑1 header structure element, apply a 18‑point blue font
// using StructureTextState, attach it to the tagged structure tree, and save the document.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;

            // Ensure the document has a tagged structure tree
            StructureElement root = taggedContent.RootElement;

            // Create a Header element (level 1)
            HeaderElement header = taggedContent.CreateHeaderElement(1);
            header.SetText("Document Header");

            // Apply text styling via StructureTextState (read‑only property with settable members)
            header.StructureTextState.FontSize = 18f;
            header.StructureTextState.ForegroundColor = Aspose.Pdf.Color.Blue;

            // Attach the header to the root of the structure tree
            root.AppendChild(header);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}
