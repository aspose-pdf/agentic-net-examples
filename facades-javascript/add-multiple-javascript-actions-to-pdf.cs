// Add Multiple JavaScript Actions to PDF
//
// Demonstrates binding a PDF with PdfContentEditor, combining several JavaScript snippets into a
// single OpenAction using the Document API, and saving the result as a new PDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades javascript), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string outputPath = "multiScript.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"File not found: {sourcePath}");
            return;
        }

        // Create a PdfContentEditor and bind the source PDF (required by the task)
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(sourcePath);

        // Load the same PDF with the core Document API to add JavaScript actions
        using (Document doc = new Document(sourcePath))
        {
            // Define individual JavaScript snippets
            string script1 = "app.alert('First script executed');";
            string script2 = "this.print({bUI:true,bSilent:false,bShrinkToFit:true});";
            string script3 = "this.addWatermarkFromText('Confidential', new WatermarkInfo());";

            // Combine them into a single script that will run when the document is opened
            string combinedScript = $"{script1}\n{script2}\n{script3}";

            // Assign the combined script to the document's OpenAction
            doc.OpenAction = new JavascriptAction(combinedScript);

            // Save the modified document to a memory stream
            using (MemoryStream ms = new MemoryStream())
            {
                doc.Save(ms);
                ms.Position = 0;

                // Re‑bind the editor to the updated stream and save the final file
                editor.BindPdf(ms);
                editor.Save(outputPath);
            }
        }

        Console.WriteLine($"PDF with multiple JavaScript actions saved to '{outputPath}'.");
    }
}