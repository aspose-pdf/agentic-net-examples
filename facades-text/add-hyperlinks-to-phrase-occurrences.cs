// Add Hyperlinks to Phrase Occurrences in PDF
//
// Shows how to load a PDF, search for a specific phrase, and overlay web‑link annotations on each
// match using Aspose.Pdf's PdfContentEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // Needed for System.Drawing.Rectangle
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string phrase     = "Aspose.Pdf";
        const string url        = "https://www.aspose.com/pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Bind the document to PdfContentEditor (also disposable).
            using (PdfContentEditor editor = new PdfContentEditor())
            {
                editor.BindPdf(doc);

                // Search for all occurrences of the phrase.
                TextFragmentAbsorber absorber = new TextFragmentAbsorber(phrase);
                // Optional: make the search case‑insensitive.
                absorber.TextSearchOptions = new TextSearchOptions(true);
                doc.Pages.Accept(absorber);

                // Add a web link annotation over each found phrase.
                foreach (TextFragment fragment in absorber.TextFragments)
                {
                    // The fragment provides the page (1‑based) via fragment.Page.Number
                    int pageNumber = fragment.Page.Number;
                    Aspose.Pdf.Rectangle pdfRect = fragment.Rectangle;

                    // Convert Aspose.Pdf.Rectangle to System.Drawing.Rectangle
                    var linkRect = new System.Drawing.Rectangle(
                        (int)pdfRect.LLX,
                        (int)pdfRect.LLY,
                        (int)(pdfRect.URX - pdfRect.LLX),
                        (int)(pdfRect.URY - pdfRect.LLY));

                    // Correct overload: rectangle first, then URL, then page number.
                    editor.CreateWebLink(linkRect, url, pageNumber);
                }

                // Save the modified PDF.
                editor.Save(outputPath);
            }
        }

        Console.WriteLine($"Hyperlinked PDF saved to '{outputPath}'.");
    }
}
