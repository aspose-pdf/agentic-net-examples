// Extract PDF Header Text with TextAbsorber
//
// Demonstrates loading a PDF, configuring TextSearchOptions to a header rectangle, enabling
// page‑bounds limiting, extracting the header text with TextAbsorber, and saving it to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "output.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdf))
        {
            // Create a TextAbsorber with search options that limit extraction to the header rectangle.
            TextAbsorber absorber = new TextAbsorber
            {
                TextSearchOptions = new TextSearchOptions(true) // true => enable searching in annotations (required constructor argument)
                {
                    Rectangle = new Aspose.Pdf.Rectangle(0, 700, 595, 842),
                    LimitToPageBounds = true
                }
            };

            // Apply the absorber to all pages; the rectangle is applied per page.
            doc.Pages.Accept(absorber);

            // Retrieve the extracted header text.
            string headerText = absorber.Text ?? string.Empty;

            // Write the result to a text file.
            File.WriteAllText(outputTxt, headerText);
        }

        Console.WriteLine($"Header text extracted to '{outputTxt}'.");
    }
}
