// Add Tagged Link Element to PDF
//
// Loads a PDF, creates a tagged link structure element, attaches it to the document's structure
// tree, and saves the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;
using Aspose.Pdf.Annotations; // for WebHyperlink

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_tagged.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                ITaggedContent tagged = doc.TaggedContent;
                tagged.SetLanguage("en-US");
                tagged.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

                StructureElement root = tagged.RootElement;

                // Create a link structure element
                LinkElement link = tagged.CreateLinkElement();
                link.SetText("Visit Aspose");
                // Assign the hyperlink using WebHyperlink (no "Link" property exists)
                link.Hyperlink = new WebHyperlink("https://www.aspose.com");
                link.AlternativeText = "Link to Aspose website";

                // Attach the link element to the root of the structure tree
                root.AppendChild(link);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Tagged PDF with link saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
