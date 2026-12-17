// Clear All Children from PDF Root Tag
//
// Shows how to load a tagged PDF, remove every child element from the document's root structure
// element using ClearChilds, optionally add a placeholder paragraph, and save the resulting file.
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

        // Load the PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access tagged content (null if the PDF is not tagged)
            ITaggedContent tagged = doc.TaggedContent;

            if (tagged != null)
            {
                // Get the root structure element
                StructureElement root = tagged.RootElement;

                // Remove all child elements from the root
                root.ClearChilds();

                // (Optional) Add a placeholder paragraph to keep the structure valid
                ParagraphElement placeholder = tagged.CreateParagraphElement();
                placeholder.SetText("All original content removed.");
                root.AppendChild(placeholder);
            }
            else
            {
                Console.WriteLine("The document is not a tagged PDF. No structural changes were applied.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Cleared PDF saved to '{outputPath}'.");
    }
}
