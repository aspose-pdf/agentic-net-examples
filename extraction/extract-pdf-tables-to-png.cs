// Extract Table Borders as PNG Images from PDF
//
// The example loads a PDF, uses TableAbsorber to locate tables, rasterizes each page to a bitmap,
// crops the table area, and saves the table borders as separate PNG files.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.Pdf;
using Aspose.Pdf.Devices;          // PngDevice for rasterizing pages
using Aspose.Pdf.Text;            // TableAbsorber and AbsorbedTable

// Alias to avoid ambiguity between System.Drawing.Rectangle and Aspose.Pdf.Rectangle
using SysRect = System.Drawing.Rectangle;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputDir = "TableImages";
        const int dpi = 300; // resolution for rasterization

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            int tableIndex = 1;
            // Iterate through each page and absorb tables
            foreach (Page page in doc.Pages)
            {
                TableAbsorber absorber = new TableAbsorber();
                absorber.Visit(page);

                foreach (AbsorbedTable tbl in absorber.TableList)
                {
                    // Get the rectangle of the table (PDF points, 1/72 inch)
                    var rect = tbl.Rectangle;

                    // Render the whole page to a bitmap at the desired DPI
                    using (MemoryStream pageStream = new MemoryStream())
                    {
                        // PngDevice can be constructed with a Resolution object
                        PngDevice pngDevice = new PngDevice(new Resolution(dpi));
                        pngDevice.Process(page, pageStream);
                        pageStream.Position = 0;
                        using (Bitmap fullPageBmp = new Bitmap(pageStream))
                        {
                            // Convert PDF points to pixels based on DPI
                            float scale = dpi / 72f;
                            int x = (int)Math.Round(rect.LLX * scale);
                            int y = (int)Math.Round((page.PageInfo.Height - rect.URY) * scale); // PDF origin is bottom‑left
                            int width = (int)Math.Round((rect.URX - rect.LLX) * scale);
                            int height = (int)Math.Round((rect.URY - rect.LLY) * scale);

                            // Ensure the rectangle is inside the bitmap bounds
                            SysRect cropRect = new SysRect(
                                Math.Max(0, x),
                                Math.Max(0, y),
                                Math.Min(width, fullPageBmp.Width - x),
                                Math.Min(height, fullPageBmp.Height - y));

                            using (Bitmap tableBmp = fullPageBmp.Clone(cropRect, fullPageBmp.PixelFormat))
                            {
                                string outPath = Path.Combine(outputDir, $"Table_{tableIndex}.png");
                                tableBmp.Save(outPath, ImageFormat.Png);
                                Console.WriteLine($"Saved table {tableIndex} from page {page.Number} to {outPath}");
                            }
                        }
                    }
                    tableIndex++;
                }
            }
        }
    }
}
