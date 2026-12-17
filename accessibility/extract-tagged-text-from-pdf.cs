// Extract Tagged Text from PDF to Consolidated File
//
// Demonstrates how to load a PDF, traverse its tagged structure tree, collect the ActualText of
// each element, and write the combined text to a single output file.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string outputTxt = "tagged_text.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPdf))
        {
            // Access tagged content
            ITaggedContent taggedContent = doc.TaggedContent;

            // Root of the structure tree
            StructureElement root = taggedContent.RootElement;

            // Collect all structure elements recursively
            var allElements = root.FindElements<StructureElement>(true);

            StringBuilder sb = new StringBuilder();

            foreach (StructureElement element in allElements)
            {
                // ActualText holds the textual content of the element
                if (!string.IsNullOrWhiteSpace(element.ActualText))
                {
                    sb.AppendLine(element.ActualText);
                }
            }

            // Write consolidated text to file
            File.WriteAllText(outputTxt, sb.ToString());
        }

        Console.WriteLine($"Tagged text extracted to '{outputTxt}'.");
    }
}