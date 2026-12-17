// Move Paragraph Down and Update Tagged Structure
//
// Shows how to shift a paragraph 20 points down on a PDF page, adjust its Position, create a
// corresponding ParagraphElement in the logical structure tree, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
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
            // Access tagged content (creates it if missing) and set basic properties
            ITaggedContent tagged = doc.TaggedContent;
            tagged.SetLanguage("en-US");
            tagged.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Root element of the logical structure tree
            StructureElement root = tagged.RootElement;

            // Work with the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Ensure the page contains at least one paragraph (TextFragment)
            if (page.Paragraphs.Count > 0 && page.Paragraphs[1] is TextFragment tf)
            {
                // Move the paragraph 20 points down (decrease Y coordinate)
                Position oldPos = tf.Position;
                tf.Position = new Position(oldPos.XIndent, oldPos.YIndent - 20);

                // Create a new ParagraphElement representing this paragraph in the structure tree
                ParagraphElement paraElem = tagged.CreateParagraphElement();
                paraElem.SetText(tf.Text);

                // Attach the paragraph element to the root of the structure tree
                root.AppendChild(paraElem);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}