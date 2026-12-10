// Create Next Page Button on PDF
//
// Shows how to load a PDF, add a ButtonField on a specific page, assign a GoToAction to navigate to
// the next page, and save the updated document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations;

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
            const int buttonPageNumber = 11; // page where the button will be placed (1‑based)
            int nextPageNumber = buttonPageNumber + 1;

            // Ensure the document actually has a next page
            if (doc.Pages.Count < nextPageNumber)
            {
                Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages; cannot create a NextPage button.");
                return;
            }

            // Create a ButtonField on the specified page. The constructor requires the target Page
            // object and a Rectangle that defines the button's position and size.
            var nextPageButton = new ButtonField(
                doc.Pages[buttonPageNumber],
                new Aspose.Pdf.Rectangle(100, 500, 200, 550))
            {
                PartialName = "NextPage",
                // DefaultAppearance must be set before NormalCaption, otherwise a NullReferenceException occurs.
                DefaultAppearance = new DefaultAppearance("Helvetica", 10, System.Drawing.Color.Black),
                NormalCaption = "Next Page",
                // Assign an action that navigates to the next page.
                OnActivated = new GoToAction(doc.Pages[nextPageNumber])
            };

            // Add the button to the form on the same page where it was created.
            doc.Form.Add(nextPageButton, buttonPageNumber);

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with button field to '{outputPath}'.");
    }
}
