// Create RTL Tagged PDF with Span Element
//
// Demonstrates how to generate a right‑to‑left (RTL) tagged PDF, add a span element containing
// Arabic text, and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string outputPath = "RTLTagged.pdf";

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Set the reading direction of the document to Right‑to‑Left
            doc.Direction = Direction.R2L; // Correct enum value

            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Obtain the tagged‑content API
            ITaggedContent tagged = doc.TaggedContent;

            // Optional: set the language to Arabic to aid RTL rendering
            tagged.SetLanguage("ar");

            // Get the root structure element (no cast required)
            StructureElement root = tagged.RootElement;

            // Create a Span element and set its text (Arabic example)
            SpanElement span = tagged.CreateSpanElement();
            span.SetText("مرحبا بالعالم"); // "Hello World" in Arabic

            // Attach the Span element to the root; this generates the BDC operators
            root.AppendChild(span);

            // Save the PDF with the RTL direction and tagging
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
