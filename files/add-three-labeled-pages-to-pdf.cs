// Add Three Labeled Pages to PDF
//
// Shows how to open (or create) a PDF, append three new pages each containing a custom label, and
// save the modified document as a new file.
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
        const string inputPath  = "InputF.pdf";
        const string outputPath = "TripleAdded.pdf";

        // If the source file does not exist, start with an empty document.
        using (Document doc = File.Exists(inputPath) ? new Document(inputPath) : new Document())
        {
            // Add three new pages, each with its own label
            for (int i = 1; i <= 3; i++)
            {
                // Append a new blank page at the end of the document
                Page newPage = doc.Pages.Add();

                // Determine the text for the current page
                string pageLabel = i switch
                {
                    1 => "Page One",
                    2 => "Page Two",
                    3 => "Page Three",
                    _ => $"Page {i}"
                };

                // Create a text fragment and add it to the page's paragraph collection
                TextFragment tf = new TextFragment(pageLabel);
                newPage.Paragraphs.Add(tf);
            }

            // Save the modified document as a new PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}
