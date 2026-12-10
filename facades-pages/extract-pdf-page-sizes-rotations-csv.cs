// Extract PDF Page Sizes and Rotations to CSV
//
// Demonstrates how to open a PDF, retrieve each page's width, height, and rotation using
// Aspose.Pdf, and write the information to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf; // for PageSize, Document, Rotation

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "pages_info.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Get total page count via PdfFileInfo (PdfPageEditor does not expose it)
        var fileInfo = new PdfFileInfo(inputPdfPath);
        int pageCount = fileInfo.NumberOfPages;
        fileInfo.Close();

        // Bind the PDF to PdfPageEditor – it provides GetPageSize (returns PageSize)
        var pageEditor = new PdfPageEditor();
        pageEditor.BindPdf(inputPdfPath);

        // Load the document to read per‑page rotation (PdfPageEditor has no GetPageRotation)
        var document = new Document(inputPdfPath);

        using (var writer = new StreamWriter(outputCsvPath))
        {
            writer.WriteLine("PageNumber,Width,Height,Rotation");

            for (int i = 1; i <= pageCount; i++)
            {
                // Get page size – returns Aspose.Pdf.PageSize
                PageSize pageSize = pageEditor.GetPageSize(i);
                double width = pageSize.Width;
                double height = pageSize.Height;

                // Get page rotation from the Document object using the Rotate property
                // The Rotate property returns a Rotation enum (None, on90, on180, on270).
                // Cast to int to obtain the degree value (0, 90, 180, 270).
                int rotation = (int)document.Pages[i].Rotate;

                writer.WriteLine($"{i},{width},{height},{rotation}");
            }
        }

        Console.WriteLine($"Page information saved to '{outputCsvPath}'.");
    }
}
