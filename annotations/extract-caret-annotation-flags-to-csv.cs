// Generate CSV Report of Caret Annotations in PDF
//
// The example loads a PDF, extracts all CaretAnnotation objects, records their flag values, and
// writes the information to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string csvReportPath = "caret_annotations_report.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Prepare CSV writer
            using (StreamWriter writer = new StreamWriter(csvReportPath))
            {
                // Write CSV header
                writer.WriteLine("PageNumber,AnnotationIndex,Flags");

                // Pages are 1‑based in Aspose.Pdf
                for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
                {
                    Page page = doc.Pages[pageNum];
                    int caretIndex = 0; // Counter for caret annotations on this page

                    // Iterate over all annotations on the page
                    foreach (Annotation annot in page.Annotations)
                    {
                        // Filter only CaretAnnotation instances
                        if (annot is CaretAnnotation caretAnnot)
                        {
                            caretIndex++;
                            // Flags is an enum; output its string representation
                            string flags = caretAnnot.Flags.ToString();
                            writer.WriteLine($"{pageNum},{caretIndex},\"{flags}\"");
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Caret annotation report generated at '{csvReportPath}'.");
    }
}