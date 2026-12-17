// Clear Children of a Section Element in a Tagged PDF
//
// Demonstrates how to load a PDF, access its tagged (logical) structure, locate the first Sect
// element, remove all of its child elements, and save the modified document.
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
            // Access the tagged content (logical structure) of the document
            ITaggedContent taggedContent = doc.TaggedContent;

            // Ensure the document actually contains a tagged structure
            if (taggedContent == null)
            {
                Console.WriteLine("The PDF is not tagged. No logical structure to modify.");
                doc.Save(outputPath); // Save unchanged PDF
                return;
            }

            // Find the first Sect element in the structure tree (recursive search)
            var sections = taggedContent.RootElement.FindElements<SectElement>(true);
            if (sections.Count == 0)
            {
                Console.WriteLine("No Sect element found in the document.");
                doc.Save(outputPath); // Save unchanged PDF
                return;
            }

            // Take the first Sect element and clear all its child elements
            SectElement section = sections[0];
            section.ClearChilds(); // Removes all children from this section

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
