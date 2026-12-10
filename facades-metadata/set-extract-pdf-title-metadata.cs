// Set and Extract PDF Title Metadata with PdfFileInfo
//
// Demonstrates how to bind a PDF file using PdfFileInfo, set the document title, save the changes,
// and then retrieve the title to write it to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string txtPath = "TitleExtract.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Bind PdfFileInfo to the PDF file
        PdfFileInfo pdfInfo = new PdfFileInfo();
        pdfInfo.BindPdf(pdfPath);

        // Set a new title for the PDF
        pdfInfo.Title = "My New PDF Title";

        // Save the updated metadata back to the same PDF file
        pdfInfo.Save(pdfPath);

        // Retrieve the title using the property
        string extractedTitle = pdfInfo.Title;

        // Write the extracted title to a text file
        File.WriteAllText(txtPath, extractedTitle);

        Console.WriteLine($"Title extracted and saved to '{txtPath}'.");
    }
}