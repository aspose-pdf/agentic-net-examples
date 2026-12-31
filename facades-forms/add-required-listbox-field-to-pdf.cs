// Add Required ListBox Field to PDF Form
//
// Shows how to bind a PDF with FormEditor, add a required ListBox field on page two, and save the
// modified document.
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
        const string inputPath = "invoice_form_v3.pdf";
        const string outputPath = "required_payment.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Bind the PDF to a FormEditor instance
        using (var editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // Items for the ListBox field (must be set before adding the field)
            string[] items = { "Credit Card", "Bank Transfer", "Cash", "Check" };
            editor.Items = items;

            // Position and size of the ListBox on page 2 (float literals required)
            float llx = 100f; // lower‑left X
            float lly = 500f; // lower‑left Y
            float urx = 250f; // upper‑right X
            float ury = 550f; // upper‑right Y

            // Add the ListBox field named "PaymentMethod"
            editor.AddField(FieldType.ListBox, "PaymentMethod", 2, llx, lly, urx, ury);

            // Mark the field as required (use SetFieldAttribute with PropertyFlag.Required)
            editor.SetFieldAttribute("PaymentMethod", PropertyFlag.Required);

            // Save the updated PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Saved required payment form to '{outputPath}'.");
    }
}
