// Extract Form Field Names in Top‑Left Quarter of PDF to CSV
//
// The example loads a PDF using Aspose.Pdf, iterates through its pages and form fields, selects
// fields that lie completely within the top‑left quarter of each page, and writes the field names
// to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "fields.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Prepare CSV writer
            using (StreamWriter writer = new StreamWriter(outputCsvPath))
            {
                // Iterate over all pages (1‑based indexing)
                for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
                {
                    Page page = doc.Pages[pageIndex];
                    double pageWidth = page.PageInfo.Width;
                    double pageHeight = page.PageInfo.Height;

                    // Define the top‑left quarter rectangle
                    double left   = 0;
                    double bottom = pageHeight / 2.0;
                    double right  = pageWidth / 2.0;
                    double top    = pageHeight;

                    // Iterate over all form fields; skip if the document has no form
                    foreach (Field field in doc.Form?.Fields ?? Enumerable.Empty<Field>())
                    {
                        // Consider only fields that belong to the current page
                        if (field.PageIndex != pageIndex)
                            continue;

                        // Get the field rectangle (Aspose.Pdf.Rectangle)
                        Aspose.Pdf.Rectangle rect = field.Rect;
                        if (rect == null)
                            continue;

                        // Check if the field lies completely within the quarter rectangle
                        bool inside =
                            rect.LLX >= left && rect.LLY >= bottom &&
                            rect.URX <= right && rect.URY <= top;

                        if (inside)
                        {
                            // Write the field name (FullName if available, otherwise Name)
                            string fieldName = !string.IsNullOrEmpty(field.FullName) ? field.FullName : field.Name;
                            writer.WriteLine(fieldName);
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Field names saved to '{outputCsvPath}'.");
    }
}