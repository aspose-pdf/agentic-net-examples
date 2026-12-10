// Add JavaScript OpenAction to PDF
//
// Creates a new PDF, adds a blank page, assigns a JavaScript alert as the document's OpenAction,
// and saves the file.
//
// Aspose.PDF for .NET 26.11.0 example (Javascript), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // Actions live in the Annotations namespace

class Program
{
    static void Main()
    {
        // Initialize a new PDF document inside a using block for proper disposal
        using (Document doc = new Document())
        {
            // Add a blank page (required for a non‑empty PDF)
            doc.Pages.Add();

            // Create a JavaScript action that shows an alert dialog
            JavascriptAction jsAction = new JavascriptAction("app.alert('Hello, world!');");

            // Assign the JavaScript action to the document's OpenAction
            doc.OpenAction = jsAction;

            // Save the PDF to disk (extension is ignored, PDF is always written)
            doc.Save("output.pdf");
        }

        Console.WriteLine("PDF with JavaScript OpenAction saved as 'output.pdf'.");
    }
}