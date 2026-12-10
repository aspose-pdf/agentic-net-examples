// Add Footnote to PDF Document
//
// Demonstrates loading a PDF, creating a TextFragment with an attached footnote (Note), and saving
// the modified document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_with_footnote.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Create a text fragment that will contain the footnote reference
            TextFragment tf = new TextFragment("Sample text with footnote");

            // Create the footnote (Note) object using the parameterless constructor
            // Note: The Note class does not expose a Number property in recent versions;
            // footnote numbering is handled automatically when the document is saved.
            Note footnote = new Note();
            footnote.Text = "This is the footnote text.";

            // Assign the footnote to the text fragment
            tf.FootNote = footnote;

            // Add the text fragment to the page's paragraphs collection
            page.Paragraphs.Add(tf);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with footnote to '{outputPath}'.");
    }
}
