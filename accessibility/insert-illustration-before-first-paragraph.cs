// Insert Illustration Element Before Paragraph in Tagged PDF
//
// Shows how to load a PDF, enable or access its tagged content, locate a paragraph element in the
// structure tree, insert a FigureElement (illustration) before that paragraph, and save the updated
// document.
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

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content API
            ITaggedContent tagged = doc.TaggedContent;

            // Ensure the document is tagged; if not, enable auto‑tagging
            if (tagged == null)
            {
                // Enable auto‑tagging for the document (if supported)
                AutoTaggingSettings.Default.EnableAutoTagging = true;
                // Re‑tag the whole document (simple approach)
                // After enabling auto‑tagging, the TaggedContent property becomes available
                tagged = doc.TaggedContent;
                if (tagged != null)
                {
                    tagged.SetLanguage("en-US");
                    tagged.SetTitle(Path.GetFileNameWithoutExtension(inputPath));
                }
                else
                {
                    Console.Error.WriteLine("Unable to enable tagging for the document.");
                    return;
                }
            }

            // Find the first paragraph element in the structure tree
            ParagraphElement paragraph = tagged.RootElement.FindElements<ParagraphElement>(true)[0];

            // Get the parent of the paragraph (usually the root element)
            StructureElement parent = paragraph.ParentElement as StructureElement ?? tagged.RootElement;

            // Determine the index of the paragraph within its parent's child collection
            int paraIndex = -1;
            for (int i = 0; i < parent.ChildElements.Count; i++)
            {
                if (parent.ChildElements[i] == paragraph)
                {
                    paraIndex = i;
                    break;
                }
            }

            if (paraIndex == -1)
            {
                Console.Error.WriteLine("Paragraph element not found in its parent's children.");
                return;
            }

            // Create a FigureElement (used for images, figures, etc.)
            FigureElement illustration = tagged.CreateFigureElement();
            illustration.AlternativeText = "Descriptive text for the illustration.";

            // Insert the illustration before the paragraph using InsertChild
            parent.InsertChild(illustration, paraIndex);

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with illustration inserted: {outputPath}");
    }
}
