// Extract Table Dimensions to CSV from PDF
//
// Shows how to load a PDF, use TableAbsorber to locate tables, calculate each table's width and
// height, and write the dimensions with page numbers to a CSV file.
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
        const string outputCsv = "tables_dimensions.csv";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // The Document.IsTagged property does not exist. Use the TaggedContent API to
            // determine whether the PDF is tagged. If TaggedContent is null the document
            // has no logical structure and we cannot extract tables.
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("The PDF is not a tagged document; no table structure can be extracted.");
                return;
            }

            // Use TableAbsorber (core API) to locate tables on each page.
            var absorber = new TableAbsorber();
            foreach (Page page in doc.Pages)
            {
                absorber.Visit(page); // Visit expects a single Page, not a collection
            }

            using (var writer = new StreamWriter(outputCsv))
            {
                // CSV header
                writer.WriteLine("PageNumber,Width,Height");

                foreach (AbsorbedTable table in absorber.TableList)
                {
                    // Rectangle defines the bounding box of the table (in points)
                    Aspose.Pdf.Rectangle rect = table.Rectangle;

                    // Calculate width and height from rectangle coordinates
                    double width = rect.URX - rect.LLX;
                    double height = rect.URY - rect.LLY;

                    // PageNum indicates on which page the table resides (correct property name)
                    int pageNumber = table.PageNum;

                    // Write a CSV line
                    writer.WriteLine($"{pageNumber},{width},{height}");
                }
            }

            Console.WriteLine($"CSV file with table dimensions saved to '{outputCsv}'.");
        }
    }
}
