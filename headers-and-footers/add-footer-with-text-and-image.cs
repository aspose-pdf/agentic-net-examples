// Add Footer with Text and Image to PDF
//
// Demonstrates loading a PDF, creating a footer that combines left‑aligned text and a right‑aligned
// image using a table, applying the footer to all pages, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string imagePath  = "logo.png";
        const string footerText = "Confidential – Company Name";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Footer image not found: {imagePath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Create a footer (HeaderFooter) and build its content
            HeaderFooter footer = new HeaderFooter();

            // Use a table to place text on the left and the image on the right
            Table table = new Table();
            table.ColumnWidths = "80% 20%"; // 80% text, 20% image (adjust as needed)
            Row row = table.Rows.Add();

            // Text cell
            Cell textCell = row.Cells.Add();
            TextFragment tf = new TextFragment(footerText);
            tf.TextState.FontSize = 9;
            tf.TextState.Font = FontRepository.FindFont("Arial");
            textCell.Paragraphs.Add(tf);

            // Image cell – keep the stream open until the document is saved
            FileStream imgStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read);
            try
            {
                Image img = new Image { ImageStream = imgStream };
                // Optional: scale the image to fit the footer height
                img.FixHeight = 15; // points; adjust as needed
                Cell imgCell = row.Cells.Add();
                imgCell.Paragraphs.Add(img);

                // Add the table to the footer
                footer.Paragraphs.Add(table);

                // Assign the footer to every page
                foreach (Page page in doc.Pages)
                {
                    page.Footer = footer;
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }
            finally
            {
                imgStream.Dispose();
            }
        }

        Console.WriteLine($"PDF with footer saved to '{outputPath}'.");
    }
}
