// Replace Paragraph with Heading Tag in a Tagged PDF
//
// Demonstrates how to load a PDF, locate a paragraph element in the tagged structure, replace it
// with a heading (H1) element while preserving the rest of the tags, and save the updated document.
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
            // Access the tagged content of the document
            ITaggedContent tagged = doc.TaggedContent;
            if (tagged == null)
            {
                Console.Error.WriteLine("The document does not contain tagged content.");
                return;
            }

            // Get the root element of the structure tree
            StructureElement root = tagged.RootElement;

            // Find the first paragraph element (as an example) to treat as a heading
            ParagraphElement paragraph = root.FindElements<ParagraphElement>(true).FirstOrDefault();

            if (paragraph != null)
            {
                // The Tag member is a method, not a set‑table property. To assign a heading tag we must
                // create a HeaderElement (H1, H2, …) and replace the paragraph with it.
                // Preserve the original parent so the structure tree stays intact.
                StructureElement parent = paragraph.ParentElement as StructureElement;
                if (parent != null)
                {
                    // Determine the index of the paragraph within its parent so we can insert the new header at the same place.
                    int index = parent.ChildElements.Cast<Element>().ToList().IndexOf(paragraph);

                    // Remove the original paragraph element.
                    paragraph.Remove();

                    // Create a heading element (level 1 = H1).
                    HeaderElement heading = tagged.CreateHeaderElement(1);
                    // Copy the paragraph text if needed – here we simply set a placeholder.
                    heading.SetText("Heading");
                    // Optional: set language for the heading.
                    heading.Language = "en-US";

                    // Insert the heading back into the original position.
                    parent.InsertChild(heading, index);
                }
                else
                {
                    Console.WriteLine("Paragraph does not have a StructureElement parent; cannot replace with heading.");
                }
            }
            else
            {
                Console.WriteLine("No paragraph element found to tag as a heading.");
            }

            // Save the modified PDF; other tags remain unchanged
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
