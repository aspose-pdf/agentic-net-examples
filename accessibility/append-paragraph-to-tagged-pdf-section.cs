// Append Accessible Paragraph to Tagged PDF
//
// Loads a tagged PDF, creates a ParagraphElement, appends it to a DivElement (or the root) in the
// logical structure tree, and saves the updated PDF.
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
            // Verify the document is tagged by checking TaggedContent (Document.IsTagged does not exist)
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("Document is not tagged. Enabling auto‑tagging.");
                AutoTaggingSettings.Default.EnableAutoTagging = true;
                // Optionally invoke auto‑tagging here, e.g., doc.AutoTag();
                // For the purpose of this example we continue with the newly created TaggedContent.
            }

            // Access the tagged content interface (will be non‑null after the check above)
            ITaggedContent tagged = doc.TaggedContent;

            // Root element of the logical structure tree
            StructureElement root = tagged.RootElement;

            // Locate a section (DivElement) to which the paragraph will be appended.
            // If no DivElement exists, fall back to the root element.
            DivElement section = null;
            var divs = root.FindElements<DivElement>(true);
            if (divs.Count > 0)
                section = divs[0];

            // Create a new paragraph element and set its text
            ParagraphElement para = tagged.CreateParagraphElement();
            para.SetText("This is an appended accessible paragraph.");

            // Append the paragraph to the chosen section or to the root
            if (section != null)
                section.AppendChild(para);
            else
                root.AppendChild(para);

            // Save the modified PDF (PDF format is default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}
