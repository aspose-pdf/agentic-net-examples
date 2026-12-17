// Assign Custom Tags to PDF Structure Elements
//
// Loads a tagged PDF, assigns custom tags to the root and a paragraph structure element, and saves
// the modified document.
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
        const string inputPath = "input_tagged.pdf";
        const string outputPath = "output_custom_tag.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has tagged content; if not, enable auto‑tagging
                if (doc.TaggedContent == null)
                {
                    Console.WriteLine("Document is not tagged. Enabling auto‑tagging.");
                    AutoTaggingSettings.Default.EnableAutoTagging = true;
                }

                ITaggedContent tagged = doc.TaggedContent;
                StructureElement root = tagged.RootElement;

                // Assign a custom tag to the root element
                root.SetTag("CustomRootTag");

                // Create a paragraph element with its own custom tag
                ParagraphElement para = tagged.CreateParagraphElement();
                para.SetText("Sample paragraph with custom tag.");
                para.SetTag("CustomParagraphTag");
                root.AppendChild(para);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with custom tags to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
