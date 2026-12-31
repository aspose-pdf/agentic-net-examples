// Copy Outer Form Field to a Specific PDF Page
//
// Demonstrates how to bind a PDF with FormEditor, copy the outer definition of a form field to a
// given page and coordinates, and save the result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf  = "source.pdf";
        const string outputPdf = "output056.pdf";
        const string fieldName = "EmailAddress";
        const int    pageNumber = 4;
        const double llx = 270;
        const double lly = 370;

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        try
        {
            // Bind the source PDF
            using (FormEditor editor = new FormEditor())
            {
                editor.BindPdf(inputPdf);

                // Copy the outer field definition of EmailAddress to page 4 at (270,370)
                // The CopyOuterField method in Aspose.Pdf.Facades requires five arguments:
                //   field name, page number (as string), an unused integer (set to 0),
                //   lower‑left X coordinate, and the Y coordinate (ordinate).
                // The last two coordinates are expected as float values.
                editor.CopyOuterField(
                    fieldName,
                    pageNumber.ToString(),   // page number as string per the API signature
                    0,                       // placeholder for the now‑obsolete "page count" argument
                    (float)llx,
                    (float)lly);

                // Save the modified PDF
                editor.Save(outputPdf);
            }

            Console.WriteLine($"Field '{fieldName}' copied to page {pageNumber} and saved as '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
