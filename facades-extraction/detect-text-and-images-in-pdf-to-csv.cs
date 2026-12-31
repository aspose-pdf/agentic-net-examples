// Detect Text and Images in PDF and Export Results to CSV
//
// Loads a PDF, checks each page for the presence of text fragments and images, and writes the
// results (page number, has text, has image) to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "result.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document using the high‑level Aspose.Pdf API.
        var pdfDocument = new Document(inputPdfPath);
        int pageCount = pdfDocument.Pages.Count;

        using (var csvWriter = new StreamWriter(outputCsvPath))
        {
            // Write CSV header.
            csvWriter.WriteLine("PageNumber,HasText,HasImage");

            // Iterate through each page and check for text and images.
            for (int pageNumber = 1; pageNumber <= pageCount; pageNumber++)
            {
                var page = pdfDocument.Pages[pageNumber];

                // ----- Text detection -----
                // A page may contain many different paragraph types; we look for any TextFragment
                // that holds non‑empty text.
                bool hasText = page.Paragraphs
                                   .OfType<TextFragment>()
                                   .Any(tf => !string.IsNullOrWhiteSpace(tf.Text));

                // ----- Image detection -----
                // Images are stored in the page resources collection.
                bool hasImage = page.Resources.Images.Count > 0;

                // Write result for the current page.
                csvWriter.WriteLine($"{pageNumber},{hasText},{hasImage}");
            }
        }

        Console.WriteLine($"Extraction completed. CSV saved to '{outputCsvPath}'.");
    }
}
