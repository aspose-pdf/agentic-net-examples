// Add Footer Text Field to Each PDF Page
//
// Demonstrates how to bind a PDF with FormEditor, add a justified footer text field to every page,
// and save the modified document as Footer.pdf.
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
        const string outputPath = "Footer.pdf";
        const string fieldBaseName = "FooterField";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the document to obtain page dimensions
        Document doc = new Document(inputPath);
        float footerHeight = 20f; // points (float required by FormEditor)

        // Create FormEditor and bind the source PDF
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            int pageCount = doc.Pages.Count;
            for (int i = 1; i <= pageCount; i++)
            {
                // Get size of the current page
                float pageWidth = (float)doc.Pages[i].PageInfo.Width;
                float pageHeight = (float)doc.Pages[i].PageInfo.Height;

                // Position the footer at the bottom of the page
                float llx = 0f;                 // left‑most coordinate
                float lly = 0f;                 // bottom‑most coordinate
                float urx = pageWidth;          // right‑most coordinate (full width)
                float ury = footerHeight;       // top of the footer rectangle

                string fieldName = $"{fieldBaseName}{i}";
                // Add a text field (empty initial value) on the current page
                editor.AddField(FieldType.Text, fieldName, i, llx, lly, urx, ury);
                // Set justified alignment for the field's content (3 = Justify)
                editor.SetFieldAlignment(fieldName, 3);
            }

            // Save the modified PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Footer added and saved to '{outputPath}'.");
    }
}
