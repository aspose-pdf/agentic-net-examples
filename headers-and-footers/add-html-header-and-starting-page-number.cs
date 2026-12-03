using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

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
            // HTML content for the header
            string htmlHeader = "<div style='font-size:14pt; color:blue;'>Report Header</div>";

            // Build a HeaderFooter and add the HTML fragment to its Paragraphs collection
            HeaderFooter header = new HeaderFooter();
            header.Paragraphs.Add(new HtmlFragment(htmlHeader));

            // Assign the same header to every page
            foreach (Page page in doc.Pages)
            {
                page.Header = header;
            }

            // Add a page‑number stamp that starts at 200
            foreach (Page page in doc.Pages)
            {
                PageNumberStamp pageNumberStamp = new PageNumberStamp
                {
                    StartingNumber = 200,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    BottomMargin = 20
                };
                page.AddStamp(pageNumberStamp);
            }

            // Resolve $p/$P placeholders used by the stamp
            doc.Pages.UpdatePagination();

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}
