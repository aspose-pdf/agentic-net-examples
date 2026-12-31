// Add Required Text Field to PDF Form
//
// Shows how to load a PDF, bind it to FormEditor, add a required single‑line text field named
// "Feedback" on the first page, and save the modified document.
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
        const string inputPath = "feedback_form.pdf";
        const string outputPath = "required_feedback.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Bind the document to FormEditor for form manipulation
            using (FormEditor editor = new FormEditor())
            {
                editor.BindPdf(doc);

                // Define the rectangle for the text field (lower‑left x/y, upper‑right x/y)
                // (llx, lly, urx, ury)
                float llx = 100f;
                float lly = 600f;
                float urx = 300f;
                float ury = 630f;

                // Add a single‑line text field named "Feedback" on page 1
                editor.AddField(FieldType.Text, "Feedback", 1, llx, lly, urx, ury);

                // Mark the field as required using the PropertyFlag enum
                editor.SetFieldAttribute("Feedback", PropertyFlag.Required);

                // Save the changes made by FormEditor
                editor.Save();
            }

            // Persist the modified PDF to disk
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved required feedback form to '{outputPath}'.");
    }
}
