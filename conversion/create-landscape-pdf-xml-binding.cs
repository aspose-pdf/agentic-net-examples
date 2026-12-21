// Create Landscape PDF Using XML PageInfo
//
// Shows how to set a PDF page to landscape orientation by defining <IsLandscape>true</IsLandscape>
// in XML and binding it to an Aspose.Pdf Document, then adding content and saving the file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.Text;
using System.Xml;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Create an empty PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Build XML that defines a single page with landscape orientation
            XmlDocument xml = new XmlDocument();
            xml.LoadXml(@"<Pdf>
                            <Pages>
                                <Page>
                                    <PageInfo>
                                        <IsLandscape>true</IsLandscape>
                                    </PageInfo>
                                </Page>
                            </Pages>
                          </Pdf>");

            // Bind the XML to the document. Use the overload that accepts a Stream so the XML
            // is interpreted as content, not as a file path (which would cause UriFormatException).
            using (MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(xml.OuterXml)))
            {
                doc.BindXml(ms);
            }

            // Add a simple text fragment to demonstrate that the page is usable
            TextFragment tf = new TextFragment("This page is landscape.");
            doc.Pages[1].Paragraphs.Add(tf);

            // Save the resulting PDF
            doc.Save("landscape.pdf");
        }

        Console.WriteLine("PDF with landscape orientation saved as 'landscape.pdf'.");
    }
}
