// Create Tagged PDF with Span Element
//
// Demonstrates how to generate a PDF with tagged content, create a Span element, and append it to
// the document's root structure, resulting in BDC operators in the saved file.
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
        const string outputPath = "TaggedContent.pdf";

        // Create a new PDF document and ensure it has at least one page
        using (Document doc = new Document())
        {
            // Add a blank page (required for any content)
            Page page = doc.Pages.Add();

            // Access the tagged content interface
            ITaggedContent tagged = doc.TaggedContent;

            // Optional: set language and title for the tagged PDF
            tagged.SetLanguage("en-US");
            tagged.SetTitle("Tagged PDF Example");

            // Get the root structure element (no cast needed)
            StructureElement root = tagged.RootElement;

            // Create a Span element, set its text, and append it to the root
            SpanElement span = tagged.CreateSpanElement();
            span.SetText("Hello, tagged PDF with a Span element.");
            root.AppendChild(span); // AppendChild with one argument

            // Save the PDF; the Span will be represented with BDC operators automatically
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}