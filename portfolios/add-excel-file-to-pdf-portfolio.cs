// Add Excel File to PDF Portfolio
//
// Shows how to embed an Excel file into a PDF portfolio, set a custom description, and save the
// portfolio as a PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string excelPath = "data.xlsx";
        const string outputPdf = "finance_portfolio.pdf";

        if (!File.Exists(excelPath))
        {
            Console.Error.WriteLine($"Excel file not found: {excelPath}");
            return;
        }

        // Create a new PDF document that will become a portfolio
        using (Document pdfDoc = new Document())
        {
            // Initialise the collection that holds embedded files (portfolio items)
            if (pdfDoc.Collection == null)
                pdfDoc.Collection = new Collection();

            // Create a FileSpecification for the Excel file with the required description
            var fileSpec = new FileSpecification(excelPath, "Financial Data")
            {
                // The file content must be supplied as a stream
                Contents = new MemoryStream(File.ReadAllBytes(excelPath))
            };

            // Add the specification to the document's collection – this creates the portfolio
            pdfDoc.Collection.Add(fileSpec);

            // Optionally set a title for the PDF (metadata)
            pdfDoc.Info.Title = "Finance Portfolio";

            // Save the resulting PDF portfolio
            pdfDoc.Save(outputPdf);
        }

        Console.WriteLine($"Portfolio PDF saved to '{outputPdf}'.");
    }
}
