// Add Span Element to Tagged PDF
//
// Demonstrates loading a PDF, accessing its tagged content, creating a Span element, appending it
// to the root structure, and saving the updated tagged PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Merging), compile-tested before publishing.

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
        const string outputPath = "UpdatedTagged.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content interface
            ITaggedContent tagged = doc.TaggedContent;

            // Optionally set language and title for the tagged PDF
            tagged.SetLanguage("en-US");
            tagged.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Get the root structure element (no cast required)
            StructureElement root = tagged.RootElement;

            // Create a Span element via the factory, set its text, and append it to the root
            SpanElement span = tagged.CreateSpanElement();
            span.SetText("This is a newly added span.");
            root.AppendChild(span); // BDC operator will be generated for this span

            // Save the updated PDF (no PreSave call needed)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated tagged PDF saved to '{outputPath}'.");
    }
}
