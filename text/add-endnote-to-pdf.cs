// Add Endnote to PDF with Aspose.Pdf
//
// Demonstrates loading a PDF, creating a TextFragment with an attached endnote, and saving the
// modified document using Aspose.Pdf for .NET.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure there is at least one page
            if (doc.Pages.Count == 0)
                doc.Pages.Add();

            // Get the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Create a text fragment that will carry an endnote
            TextFragment fragment = new TextFragment("Sample text with endnote");

            // Create the endnote (Note) and set its text
            Note endNote = new Note
            {
                Text = "This is the endnote content."
            };

            // Assign the Note to the TextFragment's EndNote property
            fragment.EndNote = endNote;

            // Add the fragment to the page's paragraph collection
            page.Paragraphs.Add(fragment);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with endnote to '{outputPath}'.");
    }
}