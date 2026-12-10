// Add Submit Button with Next Page Action to PDF
//
// Loads an existing PDF, creates a button form field named "Submit" on page 22, sets its visual
// appearance, and assigns a GoToAction that navigates to the next page when the button is clicked.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // GoToAction, PredefinedAction
using Aspose.Pdf.Forms;      // ButtonField

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            const int targetPageNumber = 22; // pages are 1‑based
            if (targetPageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages; cannot add button to page {targetPageNumber}.");
                return;
            }

            // Rectangle for the button (llx, lly, urx, ury)
            Rectangle buttonRect = new Rectangle(100, 500, 200, 550);

            // Create the button field on the target page
            ButtonField submitButton = new ButtonField(doc.Pages[targetPageNumber], buttonRect)
            {
                PartialName = "Submit",
                // Visual appearance – color of the button border/background (if supported)
                Color = Color.FromRgb(0.2, 0.5, 0.8)
            };

            // Set a default appearance so the caption can be set safely (optional for this task)
            submitButton.DefaultAppearance = new DefaultAppearance("Helvetica", 12, System.Drawing.Color.Black);
            submitButton.NormalCaption = "Submit";

            // Assign a "next page" action – go to the following page when the button is pressed
            if (targetPageNumber < doc.Pages.Count)
            {
                submitButton.OnActivated = new GoToAction(doc.Pages[targetPageNumber + 1]);
            }
            else
            {
                // If there is no next page, fallback to a JavaScript alert
                submitButton.OnActivated = new JavascriptAction("app.alert('No next page');");
            }

            // Add the button to the form on the specified page
            doc.Form.Add(submitButton, targetPageNumber);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Button added and PDF saved to '{outputPath}'.");
    }
}
