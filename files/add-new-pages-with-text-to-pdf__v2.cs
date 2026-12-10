// Add New Pages with Text to Existing PDF
//
// Demonstrates loading an existing PDF, appending two new pages, inserting text on each page, and
// saving the result as a new file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "Sample15.pdf";
        const string outputPath = "SampleSection.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF document
        using (Document doc = new Document(inputPath))
        {
            // Add the first new page at the end of the document
            Page page1 = doc.Pages.Add();

            // Insert the text "New Section" on the first new page
            TextFragment tf1 = new TextFragment("New Section");
            tf1.Position = new Position(100, 700); // position near top-left
            page1.Paragraphs.Add(tf1);

            // Add the second new page
            Page page2 = doc.Pages.Add();

            // Insert the text "Continuation" on the second new page
            TextFragment tf2 = new TextFragment("Continuation");
            tf2.Position = new Position(100, 700);
            page2.Paragraphs.Add(tf2);

            // Save the modified PDF as a new file
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF as '{outputPath}'.");
    }
}