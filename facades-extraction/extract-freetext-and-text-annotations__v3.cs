// Extract FreeText and Text Annotations from PDF
//
// Loads a PDF, iterates through all pages and extracts the contents of FreeText and Text
// (sticky‑note) annotations, writing them to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "AllAnnotations.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF document
            Document pdfDoc = new Document(inputPdf);

            using (StreamWriter writer = new StreamWriter(outputTxt, false))
            {
                // Iterate through all pages
                for (int pageIdx = 1; pageIdx <= pdfDoc.Pages.Count; pageIdx++)
                {
                    var page = pdfDoc.Pages[pageIdx];

                    // Iterate through all annotations on the current page
                    foreach (Annotation annot in page.Annotations)
                    {
                        // FreeText annotation
                        if (annot is FreeTextAnnotation freeText)
                        {
                            string content = freeText.Contents ?? string.Empty;
                            writer.WriteLine($"[FreeText] {content}");
                        }
                        // Text (sticky‑note) annotation
                        else if (annot is TextAnnotation textAnnot)
                        {
                            string content = textAnnot.Contents ?? string.Empty;
                            writer.WriteLine($"[Text] {content}");
                        }
                    }
                }
            }

            Console.WriteLine($"Annotations extracted to '{outputTxt}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
