// Create PDF Portfolio with Multiple File Types
//
// Demonstrates how to build a PDF portfolio, embed different file types (Word, Excel, image) with
// distinct descriptions, and save the collection as a single PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths to the files to be added to the portfolio
        string docPath = "sample.docx";
        string xlsPath = "sample.xlsx";
        string imgPath = "sample.jpg";

        // Verify that the input files exist
        if (!File.Exists(docPath) || !File.Exists(xlsPath) || !File.Exists(imgPath))
        {
            Console.Error.WriteLine("One or more input files are missing.");
            return;
        }

        // Create a new PDF document that will serve as the portfolio
        using (Document portfolioDoc = new Document())
        {
            // Ensure the document has a Collection object (required for portfolios)
            if (portfolioDoc.Collection == null)
                portfolioDoc.Collection = new Collection();

            // Add each file with a distinct description
            AddFileToPortfolio(portfolioDoc, docPath, "Word document describing the project");
            AddFileToPortfolio(portfolioDoc, xlsPath, "Excel spreadsheet with data analysis");
            AddFileToPortfolio(portfolioDoc, imgPath, "Image illustrating the results");

            // Save the portfolio as a PDF
            portfolioDoc.Save("mixed_files_portfolio.pdf");
        }

        Console.WriteLine("Portfolio PDF created: mixed_files_portfolio.pdf");
    }

    private static void AddFileToPortfolio(Document doc, string filePath, string description)
    {
        // Create a FileSpecification for the attachment
        var fileSpec = new FileSpecification(filePath, description)
        {
            // Load the file content into a stream; this is required for the attachment to be embedded
            Contents = new MemoryStream(File.ReadAllBytes(filePath))
        };

        // Add the specification to the document's collection (portfolio)
        doc.Collection.Add(fileSpec);
    }
}
