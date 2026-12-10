// Add a New Page with Text to an Existing PDF
//
// Demonstrates loading an existing PDF, appending a blank page, inserting a text fragment, and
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
        const string inputPath = "Sample12.pdf";
        const string outputPath = "SampleContent.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF; using ensures proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Create a text fragment containing the desired text
            TextFragment tf = new TextFragment("Content");

            // Insert the text fragment into the new page
            newPage.Paragraphs.Add(tf);

            // Save the updated PDF as a new file
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF as '{outputPath}'.");
    }
}