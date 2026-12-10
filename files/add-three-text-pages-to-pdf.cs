// Add Three Text Pages to Existing PDF
//
// Shows how to load an existing PDF, add three new pages each containing a text fragment, and save
// the modified document as a new file.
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
        const string inputPath = "Sample24.pdf";
        const string outputPath = "SampleThreePages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add three new pages with the specified text
            AddPageWithText(doc, "Page One");
            AddPageWithText(doc, "Page Two");
            AddPageWithText(doc, "Page Three");

            // Save the modified document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved new PDF with three pages to '{outputPath}'.");
    }

    // Adds a blank page to the document and inserts a text fragment
    static void AddPageWithText(Document doc, string text)
    {
        // Create a new blank page; Pages.Add() returns the new Page object
        Page newPage = doc.Pages.Add();

        // Create a text fragment containing the desired text
        TextFragment tf = new TextFragment(text);
        tf.TextState.FontSize = 24;
        tf.TextState.Font = FontRepository.FindFont("Arial");

        // Add the text fragment to the page's paragraph collection
        newPage.Paragraphs.Add(tf);
    }
}