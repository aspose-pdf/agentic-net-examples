// Get Line‑Break Notifications After Adding Multi‑Line Text
//
// Demonstrates loading a PDF, adding multi‑line text, retrieving line‑break notifications from the
// page, and saving both the modified PDF and a notification report.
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
        const string inputPath = "input.pdf";
        const string outputPdf = "output.pdf";
        const string reportPath = "notifications_report.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based; get the first page
            Page page = doc.Pages[1];

            // Add multi‑line text to the page
            string multiLineText = "First line\nSecond line\nThird line";
            TextFragment fragment = new TextFragment(multiLineText);
            page.Paragraphs.Add(fragment);

            // Retrieve line‑break notifications after adding the text
            var notifications = page.GetNotifications(); // returns a collection of notification objects

            // Build a simple text report
            using (StringWriter writer = new StringWriter())
            {
                writer.WriteLine("Line‑break notifications:");
                foreach (var note in notifications)
                {
                    // The notification object's ToString() provides a readable description
                    writer.WriteLine($"- {note}");
                }

                // Write the report to a file
                File.WriteAllText(reportPath, writer.ToString());
            }

            // Save the modified PDF (PDF format by default)
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPdf}'.");
        Console.WriteLine($"Notification report saved to '{reportPath}'.");
    }
}