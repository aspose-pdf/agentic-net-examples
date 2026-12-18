// Create PDF with Different Background Images per Page
//
// Demonstrates how to generate a PDF, add three pages, and assign a distinct background image to
// each page using ImageStamp streams.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // ImageStamp lives here

class Program
{
    static void Main()
    {
        // Paths to background image files (replace with actual file locations)
        const string bgPath1 = "background1.jpg";
        const string bgPath2 = "background2.jpg";
        const string bgPath3 = "background3.jpg";

        // Ensure all image files exist before proceeding
        if (!File.Exists(bgPath1) || !File.Exists(bgPath2) || !File.Exists(bgPath3))
        {
            Console.Error.WriteLine("One or more background image files are missing.");
            return;
        }

        // Open image streams and the PDF document within using blocks for deterministic disposal
        using (FileStream stream1 = File.OpenRead(bgPath1))
        using (FileStream stream2 = File.OpenRead(bgPath2))
        using (FileStream stream3 = File.OpenRead(bgPath3))
        using (Document doc = new Document())
        {
            // ----- Page 1 -----
            Page page1 = doc.Pages.Add();
            var stamp1 = new ImageStamp(stream1)
            {
                // Place the image behind any page content
                Background = true,
                // Stretch the image to cover the whole page
                Width = page1.PageInfo.Width,
                Height = page1.PageInfo.Height
            };
            page1.AddStamp(stamp1);

            // ----- Page 2 -----
            Page page2 = doc.Pages.Add();
            var stamp2 = new ImageStamp(stream2)
            {
                Background = true,
                Width = page2.PageInfo.Width,
                Height = page2.PageInfo.Height
            };
            page2.AddStamp(stamp2);

            // ----- Page 3 -----
            Page page3 = doc.Pages.Add();
            var stamp3 = new ImageStamp(stream3)
            {
                Background = true,
                Width = page3.PageInfo.Width,
                Height = page3.PageInfo.Height
            };
            page3.AddStamp(stamp3);

            // Save the resulting PDF
            doc.Save("output.pdf");
        }

        Console.WriteLine("PDF with three pages and distinct background images has been created.");
    }
}
