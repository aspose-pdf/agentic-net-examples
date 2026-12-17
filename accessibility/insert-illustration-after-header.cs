// Insert Illustration Element After Header in Tagged PDF
//
// Demonstrates how to load a PDF, work with its tagged structure, create a FigureElement for an
// illustration, and insert it directly after the first header element before saving the document.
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
            // Access tagged content (creates a tagged structure if none exists)
            ITaggedContent tagged = doc.TaggedContent;
            tagged.SetLanguage("en-US");
            tagged.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Root of the logical structure tree
            StructureElement root = tagged.RootElement;

            // Locate the first HeaderElement (any level) under the root
            HeaderElement header = null;
            foreach (Element child in root.ChildElements)
            {
                if (child is HeaderElement h)
                {
                    header = h;
                    break;
                }
            }

            // Create a FigureElement (used for images/illustrations)
            FigureElement illustration = tagged.CreateFigureElement();
            illustration.AlternativeText = "Illustration placed after the header.";

            if (header != null)
            {
                // Find the header's index among the root's children
                int headerIndex = -1;
                for (int i = 0; i < root.ChildElements.Count; i++)
                {
                    if (root.ChildElements[i] == header)
                    {
                        headerIndex = i;
                        break;
                    }
                }

                if (headerIndex >= 0)
                {
                    // Insert the illustration directly after the header using InsertChild
                    root.InsertChild(illustration, headerIndex + 1);
                }
                else
                {
                    // Fallback: append at the end
                    root.AppendChild(illustration);
                }
            }
            else
            {
                // No header found – simply append the illustration
                root.AppendChild(illustration);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
