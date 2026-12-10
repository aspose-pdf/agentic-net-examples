// Add Extra Page with Text to PDF
//
// Demonstrates loading an existing PDF, appending a new blank page, inserting the text "Extra", and
// saving the result as a new PDF file.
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
        const string inputPath  = "Sample6.pdf";
        const string outputPath = "SampleExtra.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Insert the text "Extra" onto the new page
            TextFragment tf = new TextFragment("Extra");
            newPage.Paragraphs.Add(tf);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved new PDF with extra page to '{outputPath}'.");
    }
}