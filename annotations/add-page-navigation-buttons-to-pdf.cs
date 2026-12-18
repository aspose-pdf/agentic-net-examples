// Add First/Prev/Next/Last Navigation Buttons to a PDF
//
// Demonstrates loading a PDF, creating form button fields on a specific page, assigning GoTo
// actions for first, previous, next, and last page navigation, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // needed for System.Drawing.Color used in DefaultAppearance
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations; // GoToAction lives here

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_with_nav_buttons.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            const int navigationPageNumber = 12;
            if (doc.Pages.Count < navigationPageNumber)
            {
                Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages; page {navigationPageNumber} is required.");
                return;
            }

            Page navPage = doc.Pages[navigationPageNumber];

            double btnWidth = 50;
            double btnHeight = 20;
            double startX = 50;   // left margin
            double startY = 750;  // top margin (Y grows upwards)

            // Helper to create a navigation button
            ButtonField CreateNavButton(string name, string caption, int targetPage)
            {
                string[] order = new[] { "First", "Prev", "Next", "Last" };
                int idx = Array.IndexOf(order, caption);
                double x1 = startX + (btnWidth + 10) * idx;
                double y1 = startY;
                double x2 = x1 + btnWidth;
                double y2 = y1 + btnHeight;

                // Use the fully‑qualified Aspose.Pdf.Rectangle to avoid ambiguity with System.Drawing.Rectangle
                Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(x1, y1, x2, y2);

                // Create the button field on the navigation page
                ButtonField btn = new ButtonField(navPage, rect)
                {
                    PartialName = name
                };

                // Appearance (font, size, color) – DefaultAppearance expects a System.Drawing.Color
                btn.DefaultAppearance = new DefaultAppearance("Helvetica", 10, System.Drawing.Color.Black);
                btn.NormalCaption = caption;

                // Border – the Border class lives in Aspose.Pdf.Annotations
                btn.Border = new Border(btn) { Width = 1 };

                // Assign the navigation action. ButtonField does not expose an "Action" property;
                // the correct property is OnActivated (or Actions.OnMouseUp, etc.).
                btn.OnActivated = new GoToAction(doc.Pages[targetPage]);

                return btn;
            }

            // First page button
            ButtonField btnFirst = CreateNavButton("btnFirst", "First", 1);
            // Previous page button (navigate to page 11 or first page if already at start)
            ButtonField btnPrev = CreateNavButton("btnPrev", "Prev", Math.Max(1, navigationPageNumber - 1));
            // Next page button (navigate to page 13 if exists, otherwise last page)
            int nextPage = Math.Min(doc.Pages.Count, navigationPageNumber + 1);
            ButtonField btnNext = CreateNavButton("btnNext", "Next", nextPage);
            // Last page button
            ButtonField btnLast = CreateNavButton("btnLast", "Last", doc.Pages.Count);

            // Add buttons to the document's form collection
            doc.Form.Add(btnFirst);
            doc.Form.Add(btnPrev);
            doc.Form.Add(btnNext);
            doc.Form.Add(btnLast);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with navigation buttons to '{outputPath}'.");
    }
}
