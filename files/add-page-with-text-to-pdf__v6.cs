// Add a New Page with Text to PDF
//
// Demonstrates opening an existing PDF, appending a blank page, inserting a text fragment on that
// page, and saving the result as a new file using Aspose.Pdf.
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
        const string inputPath = "InputV.pdf";
        const string outputPath = "InputVExtended.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Insert the desired text onto the new page
            TextFragment tf = new TextFragment("Additional Content");
            newPage.Paragraphs.Add(tf);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Extended PDF saved to '{outputPath}'.");
    }
}