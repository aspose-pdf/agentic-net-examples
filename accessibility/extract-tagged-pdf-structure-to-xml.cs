// Export Tagged PDF Structure Tree to XML
//
// Loads a PDF, checks for tagged content, retrieves the root of the logical structure tree, and
// saves that structure as an XML file.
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
        const string inputPdfPath = "input.pdf";
        const string outputXmlPath = "structure.xml";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Verify that the PDF contains a tagged structure
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("The PDF is not tagged; no structure tree to export.");
                return;
            }

            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;

            // The root of the structure tree can be obtained if needed
            StructTreeRootElement structRoot = taggedContent.StructTreeRootElement;
            // (structRoot can be inspected here – e.g., structRoot.ChildElements.Count)

            // Save the structure tree as an XML file using XmlSaveOptions.
            // XmlSaveOptions writes only the logical structure (tag tree) to the file.
            doc.Save(outputXmlPath, new XmlSaveOptions());
        }

        Console.WriteLine($"Structure tree XML saved to '{outputXmlPath}'.");
    }
}
