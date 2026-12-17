// Tag PDF Text Elements for Accessibility
//
// Loads a PDF, marks it as tagged, extracts all text fragments, creates paragraph structure
// elements for each fragment, and saves the document as a tagged PDF to improve accessibility.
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
        const string outputPath = "tagged_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document is marked as tagged (required for accessibility)
            ITaggedContent tagged = doc.TaggedContent;
            tagged.SetLanguage("en-US");
            tagged.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Get the root element of the structure tree
            StructureElement root = tagged.RootElement;

            // Extract all text fragments from the document
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            doc.Pages.Accept(absorber);

            // For each fragment, create a paragraph structure element and set its text
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                ParagraphElement para = tagged.CreateParagraphElement();
                para.SetText(fragment.Text);
                // Append the paragraph to the root (or any other container you prefer)
                root.AppendChild(para);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}
