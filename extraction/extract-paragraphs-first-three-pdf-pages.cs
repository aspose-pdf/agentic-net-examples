// Extract Paragraphs from PDF Pages 1‑3
//
// Loads a PDF document, extracts the text (treated as paragraphs) from the first three pages using
// Aspose.Pdf's TextAbsorber, and writes the combined result to an output text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "output.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // StringBuilder to accumulate extracted paragraph texts
                StringBuilder extractedText = new StringBuilder();

                // Pages are 1‑based; iterate pages 1 through 3 (or fewer if the document has less pages)
                int lastPage = Math.Min(3, pdfDoc.Pages.Count);
                for (int pageNum = 1; pageNum <= lastPage; pageNum++)
                {
                    // TextAbsorber extracts the raw text of a page. Paragraphs are separated by line breaks.
                    TextAbsorber absorber = new TextAbsorber();
                    absorber.Visit(pdfDoc.Pages[pageNum]);

                    // The Text property contains the page's text. Append it directly – the caller can treat
                    // each line break as a paragraph delimiter.
                    if (!string.IsNullOrEmpty(absorber.Text))
                    {
                        extractedText.AppendLine(absorber.Text.TrimEnd());
                    }
                }

                // Write the accumulated text to the output file
                File.WriteAllText(outputTxtPath, extractedText.ToString());

                Console.WriteLine($"Text from pages 1‑{lastPage} written to '{outputTxtPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }
}
