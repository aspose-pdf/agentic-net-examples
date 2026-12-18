// Export Redaction Annotation Fill Colors to CSV
//
// Loads a PDF, extracts all RedactionAnnotation objects, reads their FillColor values, and writes a
// CSV report containing page number, annotation index, and RGB color.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string csvPath = "redaction_report.csv";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Prepare CSV file for writing
            using (StreamWriter writer = new StreamWriter(csvPath, false))
            {
                // Write CSV header
                writer.WriteLine("PageNumber,AnnotationIndex,FillColor");

                // Iterate pages using 1‑based indexing (Aspose.Pdf uses 1‑based page numbers)
                for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
                {
                    Page page = doc.Pages[pageNum];
                    int annotationIdx = 0;

                    // Examine each annotation on the page
                    foreach (Annotation annot in page.Annotations)
                    {
                        // Process only RedactionAnnotation instances
                        if (annot is RedactionAnnotation redaction)
                        {
                            annotationIdx++;

                            // Retrieve the FillColor (Aspose.Pdf.Color) – may be null
                            Aspose.Pdf.Color fill = redaction.FillColor;

                            string colorString;
                            if (fill != null)
                            {
                                // Convert Aspose.Pdf.Color to System.Drawing.Color to access RGB components
                                System.Drawing.Color rgb = fill.ToRgb();
                                int r = rgb.R;
                                int g = rgb.G;
                                int b = rgb.B;
                                colorString = $"{r},{g},{b}";
                            }
                            else
                            {
                                colorString = "";
                            }

                            // Write CSV line for this redaction annotation
                            writer.WriteLine($"{pageNum},{annotationIdx},{colorString}");
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Redaction annotation report saved to '{csvPath}'.");
    }
}
