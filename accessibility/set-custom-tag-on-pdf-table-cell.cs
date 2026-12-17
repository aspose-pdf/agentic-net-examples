// Tag a PDF Table Cell Using Aspose.Pdf
//
// The example loads a PDF, accesses its tagged structure, finds a table cell element, sets an
// alternative text tag, and saves the updated document.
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
        const string outputPath = "output_tagged.pdf";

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

            // Verify that the document contains a structure tree
            if (tagged == null || tagged.RootElement == null)
            {
                Console.Error.WriteLine("Document does not contain tagged structure.");
                return;
            }

            // Recursively find all table cell (TD) elements in the structure tree
            var cells = tagged.RootElement.FindElements<TableTDElement>(true);
            if (cells == null || cells.Count == 0)
            {
                Console.Error.WriteLine("No table cell elements found.");
                return;
            }

            // Select the first cell (or any cell you need)
            TableTDElement cell = cells[0];

            // In recent Aspose.Pdf versions explicit BDC tagging is no longer required.
            // The logical element itself represents a <TD> tag, so we simply set optional
            // properties such as AlternativeText if needed.
            cell.AlternativeText = "Data cell with custom tag";

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
