// Add Disclaimer and Retrieve Page Notifications
//
// The example loads a PDF, adds a multi‑line disclaimer to the first page using a TextFragment,
// retrieves line‑break notifications via Page.GetNotifications, and writes those notifications to a
// text file.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output_with_disclaimer.pdf";
        const string notificationsTxtPath = "notifications.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Add a multi‑line disclaimer to the first page (pages are 1‑based)
            Page firstPage = doc.Pages[1];

            string disclaimerText = "DISCLAIMER:\n" +
                                    "This document is confidential.\n" +
                                    "Do not distribute without permission.\n" +
                                    "© 2026 Company Name.";

            // TextFragment supports newline characters for multi‑line text
            TextFragment disclaimerFragment = new TextFragment(disclaimerText)
            {
                // Optional styling
                TextState = { FontSize = 12, Font = FontRepository.FindFont("Arial") },
                // Position the disclaimer near the bottom of the page
                Position = new Position(50, 50)
            };

            // Add the fragment to the page's paragraph collection
            firstPage.Paragraphs.Add(disclaimerFragment);

            // Retrieve line‑break notifications from the page.
            // GetNotifications returns a string containing the notifications.
            string notifications = firstPage.GetNotifications();

            // Write the notifications string directly to a text file.
            File.WriteAllText(notificationsTxtPath, notifications);

            // Save the modified PDF (optional, but often desired)
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Disclaimer added and PDF saved to '{outputPdfPath}'.");
        Console.WriteLine($"Notifications written to '{notificationsTxtPath}'.");
    }
}
