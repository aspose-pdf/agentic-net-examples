// Add Signature Date Field to PDF with Justified Alignment
//
// Loads a PDF, binds it to FormEditor, adds a signature field named "SignatureDate" at the bottom
// of the first page, sets the field's text alignment to justified, and saves the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "SignedDate.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        const int pageNumber = 1;          // 1‑based page index
        const float fieldHeight = 30f;     // height of the signature field (float required)

        // Determine page width (first page) to size the signature field
        float pageWidth;
        using (var doc = new Document(inputPath))
        {
            // PageInfo.Width is double – cast to float for AddField
            pageWidth = (float)doc.Pages[pageNumber].PageInfo.Width;
        }

        // Bind the PDF to FormEditor and add the signature field
        using (var editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // Add a signature field named "SignatureDate" at the bottom of the page
            // Parameters: FieldType, name, page, llx, lly, urx, ury (all floats)
            editor.AddField(FieldType.Signature, "SignatureDate", pageNumber,
                0f, 0f, pageWidth, fieldHeight);

            // Set justified alignment for the field's text (alignment is an int)
            editor.SetFieldAlignment("SignatureDate",
                (int)Aspose.Pdf.HorizontalAlignment.Justify);

            // Save the modified PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Signed PDF saved to '{outputPath}'.");
    }
}
