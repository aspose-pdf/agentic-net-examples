// Insert $P Header into PDF Pages
//
// Demonstrates loading a PDF, adding a header containing the replaceable symbol $P to each page
// using HeaderFooter and TextFragment, and saving the modified document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                // Create a header/footer object
                HeaderFooter header = new HeaderFooter();

                // Create a text fragment containing the replaceable symbol $P
                TextFragment tf = new TextFragment("$P")
                {
                    // Optional styling – use a cross‑platform color
                    TextState = { ForegroundColor = Aspose.Pdf.Color.Black }
                };

                // Add the text fragment to the header's paragraph collection
                header.Paragraphs.Add(tf);

                // Assign the header to the current page
                doc.Pages[i].Header = header;
            }

            // Save the modified PDF (default Save writes PDF)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with headers to '{outputPath}'.");
    }
}