// Set Required Attribute on PDF Form Field
//
// Shows how to load a PDF, bind a FormEditor, mark the "Amount" form field as required using
// PropertyFlag, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations; // for PropertyFlag

class Program
{
    static void Main()
    {
        const string inputPath = "invoice_form_v2.pdf";
        const string outputPath = "required_amount.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Bind FormEditor to the document
            using (FormEditor formEditor = new FormEditor())
            {
                formEditor.BindPdf(doc);

                // Set the Required attribute on the "Amount" field
                // The overload takes only the field name and the flag; the flag is set to true.
                formEditor.SetFieldAttribute("Amount", PropertyFlag.Required);

                // Save the edited PDF directly (the overload with a destination path is the non‑obsolete one)
                formEditor.Save(outputPath);
            }
        }

        Console.WriteLine($"Saved required field PDF to '{outputPath}'.");
    }
}
