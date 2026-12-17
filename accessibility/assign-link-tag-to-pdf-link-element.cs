// Add Link Tag to PDF for Accessibility
//
// Shows how to load a PDF, create a Link element in the tagged structure, set alternative text for
// accessibility, and save the updated PDF.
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
            ITaggedContent taggedContent = doc.TaggedContent;

            // Ensure the document has a structure root
            StructureElement root = taggedContent.RootElement;

            // Create a LinkElement (represents a PDF /Link tag)
            LinkElement linkElement = taggedContent.CreateLinkElement();

            // The default tag name for a LinkElement is "Link"; no need to assign.
            // If you need to set a custom tag name, use the Tag method instead of a property:
            // linkElement.Tag("CustomLink");

            // Provide alternative text for accessibility
            linkElement.AlternativeText = "Sample hyperlink";

            // Append the link element to the structure tree
            root.AppendChild(linkElement);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}
