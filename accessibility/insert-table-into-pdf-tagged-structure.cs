// Insert Paragraph into Table in a Tagged PDF
//
// Demonstrates how to enable auto‑tagging, locate or create a TableElement in a PDF's logical
// structure, and insert a ParagraphElement as a child of the table before saving the document.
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

        // Enable auto‑tagging *before* loading the document so that a TaggedContent tree is created.
        AutoTaggingSettings.Default.EnableAutoTagging = true;

        using (Document doc = new Document(inputPath))
        {
            // The Document.IsTagged property does not exist. Use the TaggedContent property to determine tagging.
            ITaggedContent tagged = doc.TaggedContent;
            if (tagged == null)
            {
                Console.Error.WriteLine("The PDF could not be tagged.");
                return;
            }

            // Locate an existing TableElement; create one if none exists.
            TableElement table = null;
            var tables = tagged.RootElement.FindElements<TableElement>(true);
            if (tables.Count > 0)
                table = tables[0];
            else
            {
                table = tagged.CreateTableElement();
                table.AlternativeText = "Generated table";
                tagged.RootElement.AppendChild(table);
            }

            // Create a new ParagraphElement to insert under the table.
            ParagraphElement para = tagged.CreateParagraphElement();
            para.SetText("Inserted paragraph under table.");

            // Insert the paragraph as the first child of the table (index 0 = beginning).
            table.InsertChild(para, 0);

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
