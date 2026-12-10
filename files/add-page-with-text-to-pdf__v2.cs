// Add a New Page with Text to PDF
//
// Demonstrates how to open an existing PDF, append a blank page, place a text fragment on that
// page, and save the result as a new file using Aspose.Pdf.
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
        const string inputPath = "InputH.pdf";
        const string outputPath = "AddedContent.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Create a text fragment with the desired content
            TextFragment tf = new TextFragment("New Content");

            // Add the text fragment to the new page
            newPage.Paragraphs.Add(tf);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved added content PDF to '{outputPath}'.");
    }
}