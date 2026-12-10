// Create Empty PDF with AcroForm
//
// Shows how to create a new PDF document, add a page to ensure it is not completely empty, keep the
// automatically instantiated empty AcroForm, and save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "new_form.pdf";

        // Create a new empty PDF document
        using (var doc = new Document())
        {
            // Adding a page is optional but ensures the PDF is not completely empty
            doc.Pages.Add();

            // The AcroForm (doc.Form) is automatically instantiated by Aspose.Pdf.
            // No assignment is required; an empty form is already present.
            // You can verify it is empty with:
            // Console.WriteLine($"Form fields count: {doc.Form?.Fields?.Length ?? 0}");

            // Save the PDF with the (empty) AcroForm
            doc.Save(outputPath);
        }

        Console.WriteLine($"Empty AcroForm PDF saved to '{outputPath}'.");
    }
}