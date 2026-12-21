// Create PDF with TextFragment
//
// Shows how to create a new PDF document, add a blank page, insert a TextFragment, and save the
// file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "NewDocument.pdf";

        // Create a new PDF document with deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Create a text fragment containing the desired text
            TextFragment tf = new TextFragment("Hello, Aspose.Pdf!");

            // Optionally set the position of the text on the page
            // tf.Position = new Position(100, 700);

            // Insert the text fragment into the page's paragraph collection
            page.Paragraphs.Add(tf);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF created: {outputPath}");
    }
}