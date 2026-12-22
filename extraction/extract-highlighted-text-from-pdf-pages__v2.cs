// Load PDF, extract highlighted text from annotations on pages 8 to 10 using
// TextMarkupAnnotation.GetMarkedTextFragments, and write to output.txt.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "output.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal.
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Prepare a StreamWriter to write extracted text.
            using (StreamWriter writer = new StreamWriter(outputTxtPath, false))
            {
                // Pages are 1‑based in Aspose.Pdf. Iterate pages 8 through 10 inclusive.
                for (int pageNumber = 8; pageNumber <= 10 && pageNumber <= pdfDoc.Pages.Count; pageNumber++)
                {
                    Page page = pdfDoc.Pages[pageNumber];

                    // Iterate all annotations on the current page.
                    foreach (Annotation annotation in page.Annotations)
                    {
                        // We are interested only in highlight annotations.
                        if (annotation is HighlightAnnotation highlight)
                        {
                            // Get the text fragments that are marked by this highlight.
                            TextFragmentCollection fragments = highlight.GetMarkedTextFragments();

                            // Write each fragment's text to the output file.
                            foreach (TextFragment fragment in fragments)
                            {
                                writer.WriteLine(fragment.Text);
                            }
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Highlighted text extracted to '{outputTxtPath}'.");
    }
}